using System.Linq;
using Testify.Application.BaseInfos.PersonManagement.SearchPersons;
using Testify.Domain.BaseInfo.Users;

namespace Testify.Application.BaseInfos.UserManagement.SearchUsers;

public interface ISearchUsers
{
    IQueryable<User> Respond(Request request = null);

    public class Request
    {
        public int? Id { get; set; }
        public string Email { get; set; }
        public string[] KeyWords { get; set; }
        public ISearchPersons.Request PersonRequest { get; set; }
    }
}