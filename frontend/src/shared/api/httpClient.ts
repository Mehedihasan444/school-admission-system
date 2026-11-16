import { getRuntimeConfig } from "@/shared/api/runtimeConfig"
import { ApiError, isApiError } from "@/shared/api/ApiError"
import { observeServerDate } from "@/shared/api/serverClock"
import { getSession, setSession, type Session } from "@/shared/api/session"

interface ErrorEnvelope {
  error?: { code?: string; message?: string }
}

async function readJson<T>(response: Response): Promise<T | null> {
  const contentType = response.headers.get("content-type") ?? ""
  if (!contentType.includes("application/json")) {
    return null
  }
  return (await response.json().catch(() => null)) as T | null
}

async function request<T>(path: string, init: RequestInit): Promise<T> {
  const token = getSession()?.accessToken

  let response: Response
  try {
    response = await fetch(`${getRuntimeConfig().API_BASE_URL}${path}`, {
      ...init,
      credentials: "include",
      headers: {
        "Content-Type": "application/json",
        ...(token ? { Authorization: `Bearer ${token}` } : {}),
        ...init.headers,
      },
    })
  } catch {
    throw new ApiError(0, "NETWORK", "network")
  }

  observeServerDate(response)

  if (!response.ok) {
    const body = (await readJson<ErrorEnvelope>(response)) ?? {}
    throw new ApiError(
      response.status,
      body.error?.code ?? "UNKNOWN",
      body.error?.message ?? ""
    )
  }

  if (response.status === 204) {
    return undefined as unknown as T
  }

  return (await response.json()) as T
}

function isUnauthenticated(error: unknown): boolean {
  return isApiError(error) && error.code === "UNAUTHENTICATED"
}

async function requestNewSession(): Promise<Session | null> {
  try {
    const session = await request<Session>("/auth/refresh", { method: "POST" })
    setSession(session)
    return session
  } catch (error) {
    if (!isUnauthenticated(error)) {
      throw error
    }
    setSession(null)
    return null
  }
}

let pendingRefresh: Promise<Session | null> | null = null

/**
 * Refresh tokens work once. Callers in this tab share one request, and the lock
 * makes other tabs wait until the new cookie is stored.
 */
export function refreshSession(): Promise<Session | null> {
  pendingRefresh ??= Promise.resolve(
    navigator.locks
      ? navigator.locks.request("session-refresh", requestNewSession)
      : requestNewSession()
  ).finally(() => {
    pendingRefresh = null
  })
  return pendingRefresh
}

export async function api<T>(path: string, init: RequestInit = {}): Promise<T> {
  const session = getSession()
  try {
    return await request<T>(path, init)
  } catch (error) {
    if (!session || !isUnauthenticated(error)) {
      throw error
    }

    // Another tab may have signed in as someone else in the meantime.
    const renewed = await refreshSession()
    if (renewed?.user.id !== session.user.id) {
      throw error
    }
    return request<T>(path, init)
  }
}
