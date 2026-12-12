using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using PracticeProject.Domain.BaseInfo.Exams;

namespace PracticeProject.Persistence.EntityConfigurations.Exams;

public class ExamConfiguration : EntityTypeConfiguration<Exam>
{
    public ExamConfiguration()
    {
        ToTable("Exams");
        
        HasKey(e => e.Id);
        
        HasRequired(e => e.Instructor).WithMany().HasForeignKey(e => e.InstructorId);
        
        Property(e => e.InstructorId).HasColumnAnnotation(
            IndexAnnotation.AnnotationName,
            new IndexAnnotation(
                new IndexAttribute("IX_Exam_InstructorId")
                {
                    IsUnique = true
                }
            )
        );
        
        Property(e => e.State).IsRequired();
        
        Property(e => e.Title).IsRequired().HasMaxLength(50);
        
        Property(e => e.Description).IsRequired().HasMaxLength(150);

        Property(e => e.Difficulty).IsRequired();

        HasMany(e => e.Questions).WithRequired().HasForeignKey(q => q.ExamId);
        
        Property(e => e.TimeLimit).IsRequired();
        
        Property(e => e.CreatedAt).IsRequired();
        
        Property(e => e.StartedAt).IsRequired();
        
        Property(e => e.FinishedAt).IsRequired();

        Property(e => e.UpdatedAt).IsRequired();

        Property(e => e.HasNegativePoint).IsRequired();
        
        Property(e => e.IncorrectAnswersPerNegativePoint).IsOptional();

        Property(e => e.Token).IsRequired();
    }
}