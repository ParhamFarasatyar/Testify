using System.Linq;
using Testify.Domain;

namespace Testify.Application.BaseInfos.Extensions;

public static class QueryableExtensions
{
    public static IQueryable<TEntity> FilterById<TEntity>(this IQueryable<TEntity> items, int? id)
        where TEntity : class, IEntity
    {
        return id is null ? items : items.Where(r => r.Id == id);
    }
}