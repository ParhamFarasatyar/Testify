using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using PracticeProject.Domain.BaseInfo.Answers;

namespace PracticeProject.Persistence.EntityConfigurations.Answers;

public class AnswerConfiguration : EntityTypeConfiguration<Answer>
{
    public AnswerConfiguration()
    {
        HasKey(a => a.Id);
        
        HasRequired(a => a.Question).WithMany().HasForeignKey(a => a.QuestionId);
        
        HasOptional(a => a.QuestionOption).WithMany().HasForeignKey(a => a.QuestionOptionId);
    }
}