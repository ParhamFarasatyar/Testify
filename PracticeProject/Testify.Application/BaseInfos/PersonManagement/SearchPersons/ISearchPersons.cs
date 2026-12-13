using System.Linq;
using Testify.Domain.BaseInfo.Persons;

namespace Testify.Application.BaseInfos.PersonManagement.SearchPersons;

public interface ISearchPersons
{
    IQueryable<Person> Respond(Request requset = null);

    class Request
    {
        public int? Id { get; set; }
        public string[] Keywords { get; set; }
    }
}