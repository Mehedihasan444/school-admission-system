import { Badge } from "@/components/ui/badge"
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table"
import { useMyFees } from "@/features/fees/hooks/useMyFees"
import { formatAmount } from "@/features/fees/model/amount"
import type { MyFee } from "@/features/fees/model/types"
import { ListCard } from "@/shared/components/ListCard"
import { QueryResult } from "@/shared/components/QueryResult"
import { SectionHeading } from "@/shared/components/SectionHeading"
import { messages } from "@/shared/i18n/messages.bn"
import { formatDateBn } from "@/shared/lib/format"

function FeeState({ fee }: { fee: MyFee }) {
  if (fee.payment) {
    return <Badge variant="outline">{messages.fees.paid}</Badge>
  }
  return fee.isOverdue ? (
    <Badge variant="destructive">{messages.fees.overdue}</Badge>
  ) : (
    <Badge variant="secondary">{messages.fees.unpaid}</Badge>
  )
}

function getTotalDue(fees: MyFee[]): number {
  return fees.reduce((sum, fee) => (fee.payment ? sum : sum + fee.amount), 0)
}

export function MyFees() {
  return (
    <section className="flex flex-col gap-4" aria-labelledby="my-fees-heading">
      <SectionHeading id="my-fees-heading" title={messages.fees.myHeading} />
      <QueryResult query={useMyFees()}>
        {(fees) => (
          <>
            <p className="text-sm">
              {messages.fees.totalDue}:{" "}
              <strong>{formatAmount(getTotalDue(fees))}</strong>
            </p>
            <ListCard
              isEmpty={fees.length === 0}
              emptyMessage={messages.fees.myEmpty}
            >
              <Table>
                <TableHeader>
                  <TableRow>
                    <TableHead>{messages.fees.title}</TableHead>
                    <TableHead>{messages.fees.amount}</TableHead>
                    <TableHead>{messages.fees.state}</TableHead>
                    <TableHead>{messages.fees.dueOn}</TableHead>
                    <TableHead>{messages.fees.receipt}</TableHead>
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {fees.map((fee) => (
                    <TableRow key={fee.id}>
                      <TableCell>
                        <div className="font-medium">{fee.title}</div>
                        <div className="text-xs text-muted-foreground">
                          {fee.className}
                        </div>
                      </TableCell>
                      <TableCell>{formatAmount(fee.amount)}</TableCell>
                      <TableCell>
                        <FeeState fee={fee} />
                      </TableCell>
                      <TableCell>{formatDateBn(fee.dueOn)}</TableCell>
                      <TableCell className="font-mono">
                        {fee.payment?.receiptNo ?? "—"}
                      </TableCell>
                    </TableRow>
                  ))}
                </TableBody>
              </Table>
            </ListCard>
          </>
        )}
      </QueryResult>
    </section>
  )
}
