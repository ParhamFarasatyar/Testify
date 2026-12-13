using System.Data.Entity;
using System.Linq;
using PracticeProject.Application;
using PracticeProject.Domain.BaseInfo.Answers;
using PracticeProject.Domain.BaseInfo.ExamAttempts;
using PracticeProject.Domain.BaseInfo.Exams;
using PracticeProject.Domain.BaseInfo.Persons;
using PracticeProject.Domain.BaseInfo.Questions;
using PracticeProject.Domain.BaseInfo.Users;
using PracticeProject.Persistence.EntityConfigurations.Answers;
using PracticeProject.Persistence.EntityConfigurations.ExamAttempts;
using PracticeProject.Persistence.EntityConfigurations.Exams;
using PracticeProject.Persistence.EntityConfigurations.Logs;
using PracticeProject.Persistence.EntityConfigurations.Persons;
using PracticeProject.Persistence.EntityConfigurations.Questions;
using PracticeProject.Persistence.EntityConfigurations.Users;

namespace PracticeProject.Persistence.Contexts;

public class DataBaseContext() : DbContext("name=PracticeProject"), IDb
{
    public DbSet<User> Users { get; set; }

    public DbSet<Person> Persons { get; set; }
    
    public DbSet<Exam> Exams { get; set; }
    
    public DbSet<Question>  Questions { get; set; }
    
    public DbSet<QuestionOption>  QuestionOptions { get; set; }
    
    public DbSet<ExamAttempt>  ExamAttempts { get; set; }
    
    public DbSet<Answer>  Answers { get; set; }

    IQueryable<TEntity> IDb.Query<TEntity>()
    {
        return base.Set<TEntity>().AsNoTracking();
    }

    IQueryable<TEntity> IDb.Set<TEntity>()
    {
        return base.Set<TEntity>();
    }

    TEntity IDb.Add<TEntity>(TEntity entity)
    {
        return base.Set<TEntity>().Add(entity);
    }

    void IDb.Remove<TEntity>(TEntity entity)
    {
        var entry = Entry(entity);

        if (entry.State == EntityState.Detached)
            base.Set<TEntity>().Attach(entity);

        base.Set<TEntity>().Remove(entity);
    }

    void IDb.DeleteById<TEntity>(int id)
    {
        var entity = new TEntity
        {
            Id = id
        };

        base.Set<TEntity>().Attach(entity);
        base.Set<TEntity>().Remove(entity);
    }

    void IDb.Update<TEntity>(TEntity entity)
    {
        Entry(entity).State = EntityState.Modified;
    }

    protected override void OnModelCreating(DbModelBuilder modelBuilder)
    {
        modelBuilder.Configurations.Add(new UserConfiguration());
        modelBuilder.Configurations.Add(new PersonConfiguration());
        modelBuilder.Configurations.Add(new LogConfiguration());
        modelBuilder.Configurations.Add(new ExamConfiguration());
        modelBuilder.Configurations.Add(new QuestionConfiguration());
        modelBuilder.Configurations.Add(new QuestionOptionConfiguration());
        modelBuilder.Configurations.Add(new ExamAttemptConfiguration());
        modelBuilder.Configurations.Add(new AnswerConfiguration());

        base.OnModelCreating(modelBuilder);
    }
}