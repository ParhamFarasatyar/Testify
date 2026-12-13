using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using PracticeProject.Domain.BaseInfo.ExamAttempts;

namespace PracticeProject.Persistence.EntityConfigurations.ExamAttempts;

public class ExamAttemptConfiguration : EntityTypeConfiguration<ExamAttempt>
{
    public ExamAttemptConfiguration()
    {
        ToTable("ExamAttempts");
        
        HasKey(x => x.Id);
        
        HasRequired(x => x.Student).WithMany().HasForeignKey(x => x.StudentId);
        Property(x => x.StudentId).HasColumnAnnotation(
            IndexAnnotation.AnnotationName,
            new IndexAnnotation(
                new IndexAttribute("IX_ExamAttempt_Student_Exam")
                {
                    IsUnique = true,
                    Order = 1
                }
            )
        );
        
        HasRequired(x => x.Exam)
            .WithMany(e => e.Attempts)
            .HasForeignKey(x => x.ExamId)
            .WillCascadeOnDelete(false);
        Property(x => x.ExamId).HasColumnAnnotation(
            IndexAnnotation.AnnotationName,
            new IndexAnnotation(
                new IndexAttribute("IX_ExamAttempt_Student_Exam")
                {
                    IsUnique = true,
                    Order = 2
                }
            )
        );

        HasMany(x => x.Answers).WithRequired(a => a.ExamAttempt).HasForeignKey(a => a.ExamAttemptId);

        Property(x => x.TotalScore).IsRequired();
    }
}