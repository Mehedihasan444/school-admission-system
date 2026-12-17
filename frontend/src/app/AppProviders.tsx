import { useEffect, useState, type ReactNode } from "react"
import { QueryClient, QueryClientProvider } from "@tanstack/react-query"
import { BrowserRouter } from "react-router"

import { queryKeys } from "@/shared/api/queryKeys"
import { getSession, subscribeToSession } from "@/shared/api/session"
import { ErrorBoundary } from "@/shared/components/ErrorBoundary"

export function AppProviders({ children }: { children: ReactNode }) {
  const [queryClient] = useState(
    () =>
      new QueryClient({
        defaultOptions: {
          queries: {
            retry: 1,
            staleTime: 1000,
          },
        },
      })
  )

  useEffect(() => {
    let userId = getSession()?.user.id
    return subscribeToSession(() => {
      const nextUserId = getSession()?.user.id
      if (nextUserId !== userId) {
        userId = nextUserId
        queryClient.removeQueries({
          predicate: ({ queryKey }) => queryKey[0] !== queryKeys.classes[0],
        })
      }
    })
  }, [queryClient])

  return (
    <ErrorBoundary>
      <QueryClientProvider client={queryClient}>
        <BrowserRouter>{children}</BrowserRouter>
      </QueryClientProvider>
    </ErrorBoundary>
  )
}
