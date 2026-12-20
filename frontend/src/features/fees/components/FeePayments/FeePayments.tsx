import { Button } from "@/components/ui/button"
import { useFeeStudents } from "@/features/fees/hooks/useFeeStudents"
import { useRecordPayment } from "@/features/fees/hooks/useRecordPayment"
import { useVoidPayment } from "@/features/fees/hooks/useVoidPayment"
import type { FeeStudent } from "@/features/fees/model/types"
import { DataTable, type DataColumn } from "@/shared/components/DataTable"
import { InlineError } from "@/shared/components/InlineError"
import { ListCard } from "@/shared/components/ListCard"
import { QueryResult } from "@/shared/components/QueryResult"
import { SectionHeading } from "@/shared/components/SectionHeading"
import { messages } from "@/shared/i18n/messages.bn"
import { formatDateBn } from "@/shared/lib/format"

const columns: DataColumn<FeeStudent>[] = [
  {
    header: messages.profile.fullName,
    cell: ({ fullName, studentNumber }) => (
      <>
        <div className="font-medium">{fullName}</div>
        <div className="text-xs text-muted-foreground tabular-nums">
          {studentNumber}
        </div>
      </>
    ),
  },
  {
    header: messages.fees.state,
    cell: ({ payment }) =>
      payment
        ? `${messages.fees.paid}, ${formatDateBn(payment.paidAt)}`
        : messages.fees.unpaid,
  },
  {
    header: messages.fees.receipt,
    cell: ({ payment }) => payment?.receiptNo ?? "—",
  },
]

interface FeePaymentsProps {
  feeId: string
}

export function FeePayments({ feeId }: FeePaymentsProps) {
  const studentsQuery = useFeeStudents(feeId)
  const recording = useRecordPayment(feeId)
  const voiding = useVoidPayment()
  const error = recording.error ?? voiding.error
  const isBusy = recording.isPending || voiding.isPending

  const handleClick = ({ studentId, payment }: FeeStudent) => {
    recording.reset()
    voiding.reset()
    if (payment) {
      voiding.mutate(payment.receiptNo)
    } else {
      recording.mutate(studentId)
    }
  }

  return (
    <section className="flex flex-col gap-4" aria-labelledby="payments-heading">
      <SectionHeading
        id="payments-heading"
        title={messages.fees.paymentsHeading}
      />

      {error ? <InlineError error={error} /> : null}

      <QueryResult query={studentsQuery}>
        {(students) => (
          <ListCard
            isEmpty={students.length === 0}
            emptyMessage={messages.fees.noStudents}
          >
            <DataTable
              columns={[
                ...columns,
                {
                  header: messages.list.actions,
                  isAction: true,
                  cell: (student) => {
                    const label = student.payment
                      ? messages.fees.void
                      : messages.fees.receive
                    return (
                      <Button
                        type="button"
                        variant={student.payment ? "outline" : "default"}
                        size="sm"
                        disabled={isBusy}
                        aria-label={`${label}: ${student.fullName}`}
                        onClick={() => handleClick(student)}
                      >
                        {label}
                      </Button>
                    )
                  },
                },
              ]}
              rows={students}
              getKey={({ studentId }) => studentId}
            />
          </ListCard>
        )}
      </QueryResult>
    </section>
  )
}
