import { Badge } from "@/components/ui/badge"
import { useMyFees } from "@/features/fees/hooks/useMyFees"
import type { MyFee } from "@/features/fees/model/types"
import { DataTable, type DataColumn } from "@/shared/components/DataTable"
import { ListCard } from "@/shared/components/ListCard"
import { QueryResult } from "@/shared/components/QueryResult"
import { SectionHeading } from "@/shared/components/SectionHeading"
import { messages } from "@/shared/i18n/messages.bn"
import { formatAmount, formatDateBn } from "@/shared/lib/format"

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

const columns: DataColumn<MyFee>[] = [
  {
    header: messages.fees.title,
    cell: ({ title, className }) => (
      <>
        <div className="font-medium">{title}</div>
        <div className="text-xs text-muted-foreground">{className}</div>
      </>
    ),
  },
  { header: messages.fees.amount, cell: ({ amount }) => formatAmount(amount) },
  { header: messages.fees.state, cell: (fee) => <FeeState fee={fee} /> },
  { header: messages.fees.dueOn, cell: ({ dueOn }) => formatDateBn(dueOn) },
  {
    header: messages.fees.receipt,
    cell: ({ payment }) => payment?.receiptNo ?? "—",
  },
]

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
              <DataTable
                columns={columns}
                rows={fees}
                getKey={({ id }) => id}
              />
            </ListCard>
          </>
        )}
      </QueryResult>
    </section>
  )
}
