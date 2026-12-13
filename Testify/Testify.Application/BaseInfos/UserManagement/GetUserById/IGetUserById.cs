using Testify.Domain.BaseInfo.Users;

namespace Testify.Application.BaseInfos.UserManagement.GetUserById;

public interface IGetUserById
{
    User Execute(int id);
}