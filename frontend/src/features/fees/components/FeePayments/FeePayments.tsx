import { Button } from "@/components/ui/button"
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table"
import { useFeeStudents } from "@/features/fees/hooks/useFeeStudents"
import { useRecordPayment } from "@/features/fees/hooks/useRecordPayment"
import { useVoidPayment } from "@/features/fees/hooks/useVoidPayment"
import type { FeeStudent } from "@/features/fees/model/types"
import { InlineError } from "@/shared/components/InlineError"
import { ListCard } from "@/shared/components/ListCard"
import { QueryResult } from "@/shared/components/QueryResult"
import { SectionHeading } from "@/shared/components/SectionHeading"
import { messages } from "@/shared/i18n/messages.bn"
import { formatDateBn } from "@/shared/lib/format"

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
            <Table>
              <TableHeader>
                <TableRow>
                  <TableHead>{messages.profile.fullName}</TableHead>
                  <TableHead>{messages.fees.state}</TableHead>
                  <TableHead>{messages.fees.receipt}</TableHead>
                  <TableHead>
                    <span className="sr-only">{messages.list.actions}</span>
                  </TableHead>
                </TableRow>
              </TableHeader>
              <TableBody>
                {students.map((student) => {
                  const { payment } = student
                  const label = payment
                    ? messages.fees.void
                    : messages.fees.receive

                  return (
                    <TableRow key={student.studentId}>
                      <TableCell>
                        <div className="font-medium">{student.fullName}</div>
                        <div className="font-mono text-xs text-muted-foreground">
                          {student.studentNumber}
                        </div>
                      </TableCell>
                      <TableCell>
                        {payment
                          ? `${messages.fees.paid}, ${formatDateBn(payment.paidAt)}`
                          : messages.fees.unpaid}
                      </TableCell>
                      <TableCell className="font-mono">
                        {payment?.receiptNo ?? "—"}
                      </TableCell>
                      <TableCell className="text-right">
                        <Button
                          type="button"
                          variant={payment ? "outline" : "default"}
                          size="sm"
                          disabled={isBusy}
                          aria-label={`${label}: ${student.fullName}`}
                          onClick={() => handleClick(student)}
                        >
                          {label}
                        </Button>
                      </TableCell>
                    </TableRow>
                  )
                })}
              </TableBody>
            </Table>
          </ListCard>
        )}
      </QueryResult>
    </section>
  )
}
