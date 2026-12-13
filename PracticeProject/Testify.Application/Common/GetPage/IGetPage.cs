using System.Collections.Generic;
using System.Linq;

namespace Testify.Application.Common.GetPage;

public interface IGetPage
{
    Response<T> Respond<T>(IQueryable<T> items, Request request);

    public class Request
    {
        public int PageNumber { get; set; }
        public int? PageSize { get; set; }
    }

    public class Response<T>
    {
        public IQueryable<T> Items { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }
    }
}
