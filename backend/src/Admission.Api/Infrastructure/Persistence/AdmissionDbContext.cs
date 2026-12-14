using Admission.Domain;
using Microsoft.EntityFrameworkCore;

namespace Admission.Infrastructure.Persistence;

public sealed class AdmissionDbContext : DbContext
{
  public AdmissionDbContext(DbContextOptions<AdmissionDbContext> options) : base(options) { }

  public DbSet<ClassEntity> Classes => Set<ClassEntity>();
  public DbSet<Hold> Holds => Set<Hold>();
  public DbSet<User> Users => Set<User>();
  public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
  public DbSet<StudentProfile> StudentProfiles => Set<StudentProfile>();
  public DbSet<TeacherProfile> TeacherProfiles => Set<TeacherProfile>();
  public DbSet<Section> Sections => Set<Section>();
  public DbSet<SectionStudent> SectionStudents => Set<SectionStudent>();
  public DbSet<Subject> Subjects => Set<Subject>();
  public DbSet<RoutinePeriod> RoutinePeriods => Set<RoutinePeriod>();
  public DbSet<AttendanceRecord> AttendanceRecords => Set<AttendanceRecord>();
  public DbSet<Exam> Exams => Set<Exam>();
  public DbSet<ExamMark> ExamMarks => Set<ExamMark>();
  public DbSet<Fee> Fees => Set<Fee>();
  public DbSet<FeePayment> FeePayments => Set<FeePayment>();
  public DbSet<Notice> Notices => Set<Notice>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.ApplyConfigurationsFromAssembly(typeof(AdmissionDbContext).Assembly);
  }
}
