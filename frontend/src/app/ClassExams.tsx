import {
  ExamPanel,
  ExamPicker,
  ExamResults,
  MarksSheet,
} from "@/features/exams"
import { SubjectPicker } from "@/features/subjects"

interface ClassExamsProps {
  classId: string
}

/** Marks while an exam is open, results once it is published. */
export function ClassExams({ classId }: ClassExamsProps) {
  return (
    <>
      <ExamPanel classId={classId} />
      <ExamPicker classId={classId}>
        {(exam) =>
          exam.isPublished ? (
            <ExamResults examId={exam.id} />
          ) : (
            <SubjectPicker classId={classId}>
              {(subjectId) => <MarksSheet exam={exam} subjectId={subjectId} />}
            </SubjectPicker>
          )
        }
      </ExamPicker>
    </>
  )
}
