using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using PracticeProject.Domain.BaseInfo.Answers;

namespace PracticeProject.Persistence.EntityConfigurations.Answers;

public class AnswerConfiguration : EntityTypeConfiguration<Answer>
{
    public AnswerConfiguration()
    {
        ToTable("Answers");

        HasKey(a => a.Id);
        
        HasRequired(a => a.Question)
            .WithMany(q => q.Answers)
            .HasForeignKey(a => a.QuestionId)
            .WillCascadeOnDelete(false);

        HasOptional(a => a.QuestionOption)
            .WithMany()
            .HasForeignKey(a => a.QuestionOptionId);

        Property(a => a.ExamAttemptId).HasColumnAnnotation(
            IndexAnnotation.AnnotationName,
            new IndexAnnotation(
                new IndexAttribute("IX_Answer_ExamAttempt_Question")
                {
                    IsUnique = true,
                    Order = 1
                }
            )
        );

        Property(a => a.QuestionId).HasColumnAnnotation(
            IndexAnnotation.AnnotationName,
            new IndexAnnotation(
                new IndexAttribute("IX_Answer_ExamAttempt_Question")
                {
                    IsUnique = true,
                    Order = 2
                }
            )
        );
    }
}
