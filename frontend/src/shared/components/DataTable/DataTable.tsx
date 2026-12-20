import type { ReactNode } from "react"

import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table"
import { cn } from "@/lib/utils"

export interface DataColumn<T> {
  header: string
  cell: (row: T) => ReactNode
  /** For buttons: the header is only read out. */
  isAction?: boolean
}

interface DataTableProps<T> {
  columns: DataColumn<T>[]
  rows: T[]
  getKey: (row: T) => string
}

/**
 * A table that turns each row into a labelled block on phones. The roles are
 * written out because browsers drop them once a table is no longer displayed
 * as one.
 */
export function DataTable<T>({ columns, rows, getKey }: DataTableProps<T>) {
  return (
    <Table role="table" className="max-md:block">
      <TableHeader role="rowgroup" className="max-md:sr-only">
        <TableRow role="row">
          {columns.map(({ header, isAction }) => (
            <TableHead key={header} role="columnheader">
              {isAction ? <span className="sr-only">{header}</span> : header}
            </TableHead>
          ))}
        </TableRow>
      </TableHeader>
      <TableBody role="rowgroup" className="max-md:block">
        {rows.map((row) => (
          <TableRow
            key={getKey(row)}
            role="row"
            className="max-md:flex max-md:flex-col max-md:gap-2 max-md:p-4"
          >
            {columns.map(({ header, cell, isAction }, index) => (
              <TableCell
                key={header}
                role="cell"
                data-label={index === 0 || isAction ? undefined : header}
                className={cn(
                  "max-md:p-0 max-md:whitespace-normal",
                  index > 0 &&
                    !isAction &&
                    "max-md:flex max-md:justify-between max-md:gap-4 max-md:text-right max-md:before:shrink-0 max-md:before:text-muted-foreground max-md:before:content-[attr(data-label)]",
                  isAction && "max-md:pt-1 md:text-right"
                )}
              >
                {cell(row)}
              </TableCell>
            ))}
          </TableRow>
        ))}
      </TableBody>
    </Table>
  )
}
