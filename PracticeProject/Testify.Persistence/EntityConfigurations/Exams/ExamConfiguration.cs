using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Testify.Domain.BaseInfo.Exams;

namespace Testify.Persistence.EntityConfigurations.Exams;

public class ExamConfiguration : EntityTypeConfiguration<Exam>
{
    public ExamConfiguration()
    {
        ToTable("Exams");
        
        HasKey(e => e.Id);
        
        HasRequired(e => e.Instructor).WithMany().HasForeignKey(e => e.InstructorId);
        
        Property(e => e.State).IsRequired();
        
        Property(e => e.Title).IsRequired().HasMaxLength(50);
        
        Property(e => e.Description).IsOptional().HasMaxLength(150);

        Property(e => e.Difficulty).IsRequired();

        HasMany(e => e.Questions).WithRequired(q => q.Exam).HasForeignKey(q => q.ExamId);
        
        Property(e => e.TimeLimit).IsRequired();
        
        Property(e => e.CreatedAt).IsRequired();
        
        Property(e => e.StartedAt).IsOptional();
        
        Property(e => e.FinishedAt).IsOptional();

        Property(e => e.UpdatedAt).IsRequired();

        Property(e => e.HasNegativePoint).IsRequired();
        
        Property(e => e.IncorrectAnswersPerNegativePoint).IsOptional();

        Property(e => e.Token).IsRequired().HasMaxLength(200);
    }
}