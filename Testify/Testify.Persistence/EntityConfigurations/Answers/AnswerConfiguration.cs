using System.Data.Entity.ModelConfiguration;
using Testify.Domain.BaseInfo.Answers;

namespace Testify.Persistence.EntityConfigurations.Answers;

public class AnswerConfiguration : EntityTypeConfiguration<Answer>
{
    public AnswerConfiguration()
    {
        ToTable("Answers");

        HasKey(a => a.Id);

        HasOptional(a => a.Question)
            .WithMany(q => q.Answers)
            .HasForeignKey(a => a.QuestionId)
            .WillCascadeOnDelete(false);

        HasOptional(a => a.QuestionOption)
            .WithMany()
            .HasForeignKey(a => a.QuestionOptionId);

        Property(a => a.QuestionTitle).IsRequired().HasMaxLength(50);

        Property(a => a.SelectedOption).IsOptional().HasMaxLength(200);

        Property(a => a.IsCorrect).IsRequired();
    }
}
