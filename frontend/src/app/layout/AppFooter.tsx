import { messages } from "@/shared/i18n/messages.bn"
import { formatYearBn } from "@/shared/lib/format"
import { getSchoolToday } from "@/shared/lib/schoolCalendar"

const SOURCE_CODE_URL =
  "https://github.com/Mehedihasan444/school-admission-system"

export function AppFooter() {
  return (
    <footer className="border-t px-4 py-4 text-xs text-muted-foreground sm:px-6 lg:px-8">
      <div className="mx-auto flex max-w-6xl flex-wrap items-center justify-between gap-x-6 gap-y-2">
        <p>
          © {formatYearBn(getSchoolToday())} {messages.layout.copyright}
        </p>
        <a
          href={SOURCE_CODE_URL}
          target="_blank"
          rel="noreferrer"
          className="rounded-sm underline-offset-4 outline-none hover:text-foreground hover:underline focus-visible:ring-2 focus-visible:ring-ring"
        >
          {messages.layout.sourceCode}
        </a>
      </div>
    </footer>
  )
}
