using System.Linq;
using Testify.Application;
using Testify.Application.BaseInfos;
using Testify.Application.BaseInfos.PersonManagement.SearchPersons;
using Testify.Application.BaseInfos.UserManagement.SearchUsers;
using Testify.Domain.BaseInfo.Users;

namespace Testify.Persistence.DataAccess.BaseInfos.UserManagement;

public class UserDataAccess(IDb db, ISearchUsers searchUsers) : IUserDataAccess
{
    public void Create(User user)
    {
        db.Add(user);
    }

    public void Delete(int id)
    {
        var user = GetById(id);

        if (user is null)
            return;

        db.Remove(user);
    }

    public User GetById(int id)
    {
        return searchUsers.Respond(new ISearchUsers.Request
        {
            Id = id
        }).SingleOrDefault(u => u.Id == id);
    }

    public User GetByEmail(string email)
    {
        return searchUsers.Respond(new ISearchUsers.Request
        {
            Email = email
        }).SingleOrDefault(r => r.Email == email);
    }

    public void Update(User user)
    {
        db.Update(user);
    }

    public bool ExistsByEmail(string email)
    {
        return searchUsers.Respond(new ISearchUsers.Request
        {
            Email = email
        }).Any();
    }

    public bool ExistsByEmail(string email, int excludedUserId)
    {
        return searchUsers.Respond(new ISearchUsers.Request
        {
            Email = email
        }).Any(u => u.Email == email && u.Id != excludedUserId);
    }
}