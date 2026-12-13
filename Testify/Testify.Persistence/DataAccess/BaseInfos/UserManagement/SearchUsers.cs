using Testify.Application;
using Testify.Application.BaseInfos.Extensions;
using Testify.Application.BaseInfos.PersonManagement.SearchPersons;
using Testify.Application.BaseInfos.UserManagement.SearchUsers;
using Testify.Domain.BaseInfo.Persons;
using Testify.Domain.BaseInfo.Users;
using System.Linq;

namespace Testify.Persistence.DataAccess.BaseInfos.UserManagement;

public class SearchUsers(IDb db, ISearchPersons searchPersons) : ISearchUsers
{
    public IQueryable<User> Respond(ISearchUsers.Request request = null)
    {
        return Respond(request, db.Query<User>());
    }

    private IQueryable<User> Respond(ISearchUsers.Request request, IQueryable<User> items)
    {
        if (request is null)
            return items;

        items = items.FilterById(request.Id);

        if (request.Email is not null)
            items = items.Where(i => i.Email.Contains(request.Email));

        if (request.KeyWords is not null)
            items = items.Where(i => 
            request.KeyWords.Any(keyword => 
            i.Email.Contains(keyword)));

        if (request.PersonRequest is not null)
            items = from user in items
                    join person in searchPersons.Respond(request.PersonRequest)
                        on user.PersonId equals person.Id
                    select user;

        return items;
    }
}