using System.Data.Entity;
using System.Linq;
using Testify.Application;
using Testify.Domain.BaseInfo.Answers;
using Testify.Domain.BaseInfo.ExamAttempts;
using Testify.Domain.BaseInfo.Exams;
using Testify.Domain.BaseInfo.Persons;
using Testify.Domain.BaseInfo.Questions;
using Testify.Domain.BaseInfo.Users;
using Testify.Persistence.EntityConfigurations.Answers;
using Testify.Persistence.EntityConfigurations.ExamAttempts;
using Testify.Persistence.EntityConfigurations.Exams;
using Testify.Persistence.EntityConfigurations.Logs;
using Testify.Persistence.EntityConfigurations.Persons;
using Testify.Persistence.EntityConfigurations.Questions;
using Testify.Persistence.EntityConfigurations.Users;

namespace Testify.Persistence.Contexts;

public class DataBaseContext() : DbContext("name=Testifydb"), IDb
{
    public DbSet<User> Users { get; set; }

    public DbSet<Person> Persons { get; set; }

    public DbSet<Exam> Exams { get; set; }

    public DbSet<Question> Questions { get; set; }

    public DbSet<QuestionOption> QuestionOptions { get; set; }

    public DbSet<ExamAttempt> ExamAttempts { get; set; }

    public DbSet<Answer> Answers { get; set; }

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

    public override int SaveChanges()
    {
        try
        {
            return base.SaveChanges();
        }
        catch
        {
            foreach (var entry in ChangeTracker.Entries().ToList())
                entry.State = EntityState.Detached;

            throw;
        }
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