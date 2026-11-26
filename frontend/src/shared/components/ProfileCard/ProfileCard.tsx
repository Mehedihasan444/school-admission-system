import { UserRound } from "lucide-react"

interface ProfileCardProps {
  heading: string
  rows: { label: string; value: string | null }[]
}

export function ProfileCard({ heading, rows }: ProfileCardProps) {
  return (
    <section
      className="rounded-xl border bg-card p-5 shadow-xs"
      aria-label={heading}
    >
      <div className="flex items-center gap-2 border-b pb-4">
        <UserRound className="size-4 text-primary" aria-hidden="true" />
        <h2 className="text-base font-semibold tracking-tight text-foreground">
          {heading}
        </h2>
      </div>
      <dl className="mt-4 flex flex-col gap-3">
        {rows.map(({ label, value }) => (
          <div key={label} className="flex justify-between gap-4 text-sm">
            <dt className="shrink-0 text-muted-foreground">{label}</dt>
            <dd className="min-w-0 text-right font-medium wrap-anywhere text-foreground">
              {value ?? "—"}
            </dd>
          </div>
        ))}
      </dl>
    </section>
  )
}
