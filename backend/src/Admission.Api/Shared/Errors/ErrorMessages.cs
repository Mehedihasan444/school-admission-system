namespace Admission.Common.Errors;

public static class ErrorMessages
{
  public const string ClassFull = "দুঃখিত, এই class-এ এখন কোনো seat খালি নেই।";
  public const string AlreadyApplied = "আপনি এই class-এ ইতিমধ্যে আবেদন করেছেন।";
  public const string HoldExpired = "আপনার আবেদনের মেয়াদ শেষ হয়ে গেছে। আবার আবেদন করুন।";
  public const string HoldNotFound = "আবেদনটি খুঁজে পাওয়া যায়নি।";
  public const string HoldCancelled = "এই আবেদনটি ইতিমধ্যে ক্যান্সেল করা হয়েছে।";
  public const string HoldAlreadyConfirmed = "এই আবেদনটি ইতিমধ্যে নিশ্চিত করা হয়েছে।";
  public const string ClassNotFound = "class-টি খুঁজে পাওয়া যায়নি।";
  public const string StudentNotFound = "শিক্ষার্থীর তথ্য খুঁজে পাওয়া যায়নি।";
  public const string TeacherNotFound = "শিক্ষকের তথ্য খুঁজে পাওয়া যায়নি।";
  public const string SectionNotFound = "section-টি খুঁজে পাওয়া যায়নি।";
  public const string SubjectNotFound = "এই class-এ বিষয়টি খুঁজে পাওয়া যায়নি।";
  public const string PeriodNotFound = "পিরিয়ডটি খুঁজে পাওয়া যায়নি।";
  public const string SectionNameTaken = "এই class-এ একই নামের section আছে।";
  public const string SubjectNameTaken = "এই class-এ একই নামের বিষয় আছে।";
  public const string SectionInUse = "এই section-এ শিক্ষার্থী, রুটিন বা হাজিরা আছে, তাই মোছা যাবে না।";
  public const string SubjectInUse = "বিষয়টি রুটিনে বা পরীক্ষার নম্বরে ব্যবহার হয়েছে, তাই এই পরিবর্তন করা যাবে না।";
  public const string SubjectHasNoTeacher = "আগে এই বিষয়ের শিক্ষক ঠিক করুন।";
  public const string StudentNotInClass = "শিক্ষার্থী এই class-এ ভর্তি নয়।";
  public const string SectionBusy = "এই সময়ে section-এর অন্য ক্লাস আছে।";
  public const string TeacherBusy = "এই সময়ে শিক্ষকের অন্য ক্লাস আছে।";
  public const string NotYourSection = "আপনি এই section-এ ক্লাস নেন না।";
  public const string StudentNotInSection = "শিক্ষার্থী এখন এই section-এ নেই। তালিকাটি আবার খুলুন।";
  public const string NotYourSubject = "আপনি এই বিষয় পড়ান না।";
  public const string ExamNotFound = "পরীক্ষাটি খুঁজে পাওয়া যায়নি।";
  public const string ExamNameTaken = "এই class-এ একই নামের পরীক্ষা আছে।";
  public const string ExamHasMarks = "এই পরীক্ষায় নম্বর দেওয়া হয়েছে, তাই মোছা যাবে না।";
  public const string ExamPublished = "ফলাফল প্রকাশ হয়ে গেছে, তাই নম্বর বদলানো যাবে না।";
  public const string ExamNotPublished = "ফলাফল এখনো প্রকাশ হয়নি।";
  public const string MarksIncomplete = "সব শিক্ষার্থীর সব বিষয়ের নম্বর দেওয়া হয়নি। কেউ অনুপস্থিত থাকলে 0 দিন।";
  public const string FeeNotFound = "ফি-টি খুঁজে পাওয়া যায়নি।";
  public const string PaymentNotFound = "জমার রসিদটি খুঁজে পাওয়া যায়নি বা আগেই বাতিল হয়েছে।";
  public const string FeeTitleTaken = "এই class-এ একই নামের ফি আছে।";
  public const string FeeHasPayments = "এই ফি-তে জমার রেকর্ড আছে, তাই মোছা যাবে না।";
  public const string FeeAlreadyPaid = "এই শিক্ষার্থীর ফি আগেই জমা হয়েছে।";
  public const string NoticeNotFound = "নোটিশটি খুঁজে পাওয়া যায়নি।";
  public const string ValidationError = "দেওয়া তথ্যে ভুল আছে। অনুগ্রহ করে যাচাই করুন।";
  public const string InvalidStudentId = "জন্ম নিবন্ধন নম্বর ১৭ অঙ্কের হতে হবে।";
  public const string Unauthenticated = "আগে লগইন করুন।";
  public const string Forbidden = "এই কাজের অনুমতি আপনার নেই।";
  public const string InvalidCredentials = "ইমেইল বা পাসওয়ার্ড ঠিক নেই।";
  public const string EmailTaken = "এই ইমেইল দিয়ে আগেই অ্যাকাউন্ট খোলা হয়েছে।";
  public const string StudentIdTaken = "এই জন্ম নিবন্ধন নম্বর দিয়ে আগেই অ্যাকাউন্ট খোলা হয়েছে।";
  public const string RateLimited = "অল্প সময়ে অনেকবার চেষ্টা করা হয়েছে। একটু পর আবার চেষ্টা করুন।";
  public const string InternalError = "সার্ভারে কোনো সমস্যা হয়েছে। আবার চেষ্টা করুন।";
}
