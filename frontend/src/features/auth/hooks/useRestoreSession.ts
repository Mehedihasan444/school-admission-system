import { useCallback, useEffect, useState } from "react"

import { refreshSession } from "@/shared/api/httpClient"

type RestoreState =
  | { status: "pending" }
  | { status: "done" }
  | { status: "failed"; error: unknown }

/** Signs the user back in from the refresh cookie when the page opens. */
export function useRestoreSession() {
  const [state, setState] = useState<RestoreState>({ status: "pending" })

  const restore = useCallback(
    () =>
      refreshSession().then(
        () => setState({ status: "done" }),
        (error: unknown) => setState({ status: "failed", error })
      ),
    []
  )

  useEffect(() => {
    void restore()
  }, [restore])

  const retry = useCallback(() => {
    setState({ status: "pending" })
    void restore()
  }, [restore])

  return { state, retry }
}
