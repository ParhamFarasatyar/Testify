using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using PracticeProject.Domain.BaseInfo.Questions;

namespace PracticeProject.Persistence.EntityConfigurations.Questions;

public class QuestionOptionConfiguration : EntityTypeConfiguration<QuestionOption>
{
    public QuestionOptionConfiguration()
    {
        HasKey(o => o.Id);
        
        Property(o => o.Content).HasMaxLength(200).IsRequired();
        
        Property(o => o.IsCorrect).IsRequired();
    }
}