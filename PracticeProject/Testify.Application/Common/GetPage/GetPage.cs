using System;
using System.Linq;

namespace Testify.Application.Common.GetPage;

public class GetPage : IGetPage
{
    private const int DefaultPageSize = 5;
    private const int MaxPageSize = 100;

    public IGetPage.Response<T> Respond<T>(IQueryable<T> items, IGetPage.Request request)
    {
        if (items is null)
            return null;

        request ??= new IGetPage.Request();

        var pageSize = request.PageSize is null || request.PageSize < 1
            ? DefaultPageSize
            : Math.Min(request.PageSize.Value, MaxPageSize);

        var pageNumber = Math.Max(1, request.PageNumber);
        var totalCount = items.Count();
        var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

        pageNumber = totalPages == 0 ? 1 : Math.Min(pageNumber, totalPages);

        return new IGetPage.Response<T>
        {
            Items = items.Skip((pageNumber - 1) * pageSize).Take(pageSize),
            TotalCount = totalCount,
            TotalPages = totalPages,
            CurrentPage = pageNumber
        };
    }
}
