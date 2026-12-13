using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Testify.Domain.BaseInfo.Questions;

namespace Testify.Persistence.EntityConfigurations.Questions;

public class QuestionConfiguration : EntityTypeConfiguration<Question>
{
    public QuestionConfiguration()
    {
        ToTable("Questions");
        
        HasKey(q => q.Id);
        
        Property(q => q.Title).IsRequired().HasMaxLength(50);
        
        Property(q => q.Content).IsRequired().HasMaxLength(2000);

        Property(q => q.Grade).IsRequired();
        
        HasMany(q => q.Options).WithRequired(q => q.Question).HasForeignKey(q => q.QuestionId);
    }
}