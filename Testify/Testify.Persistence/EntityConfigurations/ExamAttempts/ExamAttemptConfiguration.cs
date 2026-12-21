using System.Data.Entity.ModelConfiguration;
using Testify.Domain.BaseInfo.ExamAttempts;

namespace Testify.Persistence.EntityConfigurations.ExamAttempts;

public class ExamAttemptConfiguration : EntityTypeConfiguration<ExamAttempt>
{
    public ExamAttemptConfiguration()
    {
        ToTable("ExamAttempts");

        HasKey(x => x.Id);

        HasRequired(x => x.Student).WithMany().HasForeignKey(x => x.StudentId);

        HasOptional(x => x.Exam)
            .WithMany(e => e.Attempts)
            .HasForeignKey(x => x.ExamId)
            .WillCascadeOnDelete(false);

        HasMany(x => x.Answers).WithRequired(a => a.ExamAttempt).HasForeignKey(a => a.ExamAttemptId);

        Property(x => x.ExamTitle).IsRequired().HasMaxLength(50);

        Property(x => x.InstructorFullName).IsOptional().HasMaxLength(200);

        Property(x => x.TotalScore).IsRequired();

        Property(x => x.Rate).IsRequired();

        Property(x => x.EarnedScore).IsRequired();
    }
}
