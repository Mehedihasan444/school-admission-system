import { useState } from "react"

import { Button } from "@/components/ui/button"
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table"
import { SectionDialog } from "@/features/sections/components/SectionDialog"
import { useDeleteSection } from "@/features/sections/hooks/useDeleteSection"
import { useSections } from "@/features/sections/hooks/useSections"
import type { Section } from "@/features/sections/model/types"
import { InlineError } from "@/shared/components/InlineError"
import { ListCard } from "@/shared/components/ListCard"
import { QueryResult } from "@/shared/components/QueryResult"
import { RowActions } from "@/shared/components/RowActions"
import { SectionHeading } from "@/shared/components/SectionHeading"
import { messages } from "@/shared/i18n/messages.bn"
import { formatNumberBn } from "@/shared/lib/format"

interface SectionPanelProps {
  classId: string
}

export function SectionPanel({ classId }: SectionPanelProps) {
  const [editing, setEditing] = useState<Section | "new" | null>(null)
  const sectionsQuery = useSections(classId)
  const deletion = useDeleteSection()

  return (
    <section className="flex flex-col gap-4" aria-labelledby="sections-heading">
      <SectionHeading id="sections-heading" title={messages.sections.heading}>
        <Button type="button" size="sm" onClick={() => setEditing("new")}>
          {messages.sections.add}
        </Button>
      </SectionHeading>

      {deletion.error ? <InlineError error={deletion.error} /> : null}

      <QueryResult query={sectionsQuery}>
        {(sections) => (
          <ListCard
            isEmpty={sections.length === 0}
            emptyMessage={messages.sections.empty}
          >
            <Table>
              <TableHeader>
                <TableRow>
                  <TableHead>{messages.sections.name}</TableHead>
                  <TableHead>{messages.sections.studentCount}</TableHead>
                  <TableHead>
                    <span className="sr-only">{messages.list.actions}</span>
                  </TableHead>
                </TableRow>
              </TableHeader>
              <TableBody>
                {sections.map((section) => (
                  <TableRow key={section.id}>
                    <TableCell className="font-medium">
                      {section.name}
                    </TableCell>
                    <TableCell>
                      {formatNumberBn(section.studentCount)}
                    </TableCell>
                    <TableCell>
                      <RowActions
                        name={section.name}
                        isDeleting={deletion.isPending}
                        onEdit={() => setEditing(section)}
                        onDelete={() => deletion.mutate(section.id)}
                      />
                    </TableCell>
                  </TableRow>
                ))}
              </TableBody>
            </Table>
          </ListCard>
        )}
      </QueryResult>

      {editing ? (
        <SectionDialog
          classId={classId}
          section={editing === "new" ? undefined : editing}
          onClose={() => setEditing(null)}
        />
      ) : null}
    </section>
  )
}
