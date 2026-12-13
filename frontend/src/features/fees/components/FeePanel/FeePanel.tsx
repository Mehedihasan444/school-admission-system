import { useState } from "react"
import { Trash2 } from "lucide-react"

import { Button } from "@/components/ui/button"
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table"
import { FeeDialog } from "@/features/fees/components/FeeDialog"
import { useDeleteFee } from "@/features/fees/hooks/useDeleteFee"
import { useFees } from "@/features/fees/hooks/useFees"
import { formatAmount } from "@/features/fees/model/amount"
import { InlineError } from "@/shared/components/InlineError"
import { ListCard } from "@/shared/components/ListCard"
import { QueryResult } from "@/shared/components/QueryResult"
import { SectionHeading } from "@/shared/components/SectionHeading"
import { messages } from "@/shared/i18n/messages.bn"
import { formatDateBn, formatNumberBn } from "@/shared/lib/format"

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
            <Table>
              <TableHeader>
                <TableRow>
                  <TableHead>{messages.fees.title}</TableHead>
                  <TableHead>{messages.fees.amount}</TableHead>
                  <TableHead>{messages.fees.dueOn}</TableHead>
                  <TableHead>{messages.fees.paidCount}</TableHead>
                  <TableHead>
                    <span className="sr-only">{messages.list.actions}</span>
                  </TableHead>
                </TableRow>
              </TableHeader>
              <TableBody>
                {fees.map((fee) => (
                  <TableRow key={fee.id}>
                    <TableCell className="font-medium">{fee.title}</TableCell>
                    <TableCell>{formatAmount(fee.amount)}</TableCell>
                    <TableCell>{formatDateBn(fee.dueOn)}</TableCell>
                    <TableCell>
                      {formatNumberBn(fee.paidCount)} /{" "}
                      {formatNumberBn(fee.studentCount)}
                    </TableCell>
                    <TableCell className="text-right">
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
                    </TableCell>
                  </TableRow>
                ))}
              </TableBody>
            </Table>
          </ListCard>
        )}
      </QueryResult>

      {isAdding ? (
        <FeeDialog classId={classId} onClose={() => setIsAdding(false)} />
      ) : null}
    </section>
  )
}
