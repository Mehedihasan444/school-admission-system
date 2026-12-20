import { useState, type ReactNode } from "react"
import type { UseQueryResult } from "@tanstack/react-query"

import { FilterField } from "@/shared/components/FilterField"
import { FormSelect } from "@/shared/components/FormSelect"
import { ListCard } from "@/shared/components/ListCard"
import { QueryResult } from "@/shared/components/QueryResult"

interface SelectScopeProps<T extends { id: string }> {
  id: string
  label: string
  emptyMessage: string
  query: UseQueryResult<T[]>
  getLabel: (item: T) => string
  children: (item: T) => ReactNode
}

/** Lets the user choose one item, the first by default, and renders the content for it. */
export function SelectScope<T extends { id: string }>({
  id,
  label,
  emptyMessage,
  query,
  getLabel,
  children,
}: SelectScopeProps<T>) {
  const [selectedId, setSelectedId] = useState("")

  return (
    <QueryResult query={query}>
      {(items) => {
        const selected =
          items.find((item) => item.id === selectedId) ?? items[0]
        if (!selected) {
          return (
            <ListCard isEmpty emptyMessage={emptyMessage}>
              {null}
            </ListCard>
          )
        }

        return (
          <>
            <FilterField>
              <FormSelect
                id={id}
                label={label}
                value={selected.id}
                options={items.map((item) => ({
                  value: item.id,
                  label: getLabel(item),
                }))}
                onValueChange={setSelectedId}
              />
            </FilterField>
            {children(selected)}
          </>
        )
      }}
    </QueryResult>
  )
}
