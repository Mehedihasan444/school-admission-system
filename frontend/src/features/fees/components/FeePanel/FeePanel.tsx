import { useState } from "react"
import { Trash2 } from "lucide-react"

import { Button } from "@/components/ui/button"
import { FeeDialog } from "@/features/fees/components/FeeDialog"
import { useDeleteFee } from "@/features/fees/hooks/useDeleteFee"
import { useFees } from "@/features/fees/hooks/useFees"
import type { Fee } from "@/features/fees/model/types"
import { DataTable, type DataColumn } from "@/shared/components/DataTable"
import { InlineError } from "@/shared/components/InlineError"
import { ListCard } from "@/shared/components/ListCard"
import { QueryResult } from "@/shared/components/QueryResult"
import { SectionHeading } from "@/shared/components/SectionHeading"
import { messages } from "@/shared/i18n/messages.bn"
import { formatAmount, formatDateBn, formatNumberBn } from "@/shared/lib/format"

const columns: DataColumn<Fee>[] = [
  {
    header: messages.fees.title,
    cell: ({ title }) => <span className="font-medium">{title}</span>,
  },
  { header: messages.fees.amount, cell: ({ amount }) => formatAmount(amount) },
  { header: messages.fees.dueOn, cell: ({ dueOn }) => formatDateBn(dueOn) },
  {
    header: messages.fees.paidCount,
    cell: ({ paidCount, studentCount }) =>
      `${formatNumberBn(paidCount)} / ${formatNumberBn(studentCount)}`,
  },
]

interface FeePanelProps {
  classId: string
}

export function FeePanel({ classId }: FeePanelProps) {
  const [isAdding, setIsAdding] = useState(false)
  const feesQuery = useFees(classId)
  const deletion = useDeleteFee()

  return (
    <section className="flex flex-col gap-4" aria-labelledby="fees-heading">
      <SectionHeading id="fees-heading" title={messages.fees.heading}>
        <Button type="button" size="sm" onClick={() => setIsAdding(true)}>
          {messages.fees.add}
        </Button>
      </SectionHeading>

      {deletion.error ? <InlineError error={deletion.error} /> : null}

      <QueryResult query={feesQuery}>
        {(fees) => (
          <ListCard
            isEmpty={fees.length === 0}
            emptyMessage={messages.fees.empty}
          >
            <DataTable
              columns={[
                ...columns,
                {
                  header: messages.list.actions,
                  isAction: true,
                  cell: (fee) => (
                    <Button
                      type="button"
                      variant="outline"
                      size="icon-sm"
                      disabled={deletion.isPending}
                      aria-label={`${messages.list.delete}: ${fee.title}`}
                      onClick={() => deletion.mutate(fee.id)}
                    >
                      <Trash2 aria-hidden="true" />
                    </Button>
                  ),
                },
              ]}
              rows={fees}
              getKey={({ id }) => id}
            />
          </ListCard>
        )}
      </QueryResult>

      {isAdding ? (
        <FeeDialog classId={classId} onClose={() => setIsAdding(false)} />
      ) : null}
    </section>
  )
}
