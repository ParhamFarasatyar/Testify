using System;
using System.Linq;
using Testify.Domain;

namespace Testify.Application;

public interface IDb : IDisposable
{
    IQueryable<TEntity> Query<TEntity>() where TEntity : class, IEntity;

    IQueryable<TEntity> Set<TEntity>() where TEntity : class, IEntity;

    TEntity Add<TEntity>(TEntity entity) where TEntity : class, IEntity;

    void Remove<TEntity>(TEntity entity) where TEntity : class, IEntity;

    void DeleteById<TEntity>(int id) where TEntity : class, IEntity, new();

    void Update<TEntity>(TEntity entity) where TEntity : class, IEntity;

    int SaveChanges();
}