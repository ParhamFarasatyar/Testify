using System.Data;
using Testify.Application.BaseInfos.Security;
using Testify.Domain.BaseInfo.Users;
using Testify.Domain.Exceptions;

namespace Testify.Application.BaseInfos.UserManagement.LoginUser;

public class LoginUser(
    IUserDataAccess userDataAccess,
    IPasswordHasher passwordHasher,
    IPersonDataAccess personDataAccess) : ILoginUser
{
    public User Execute(ILoginUser.LoginUserRequest request)
    {
        return ValidateRequest(request);
    }

    private User ValidateRequest(ILoginUser.LoginUserRequest request)
    {
        if (request is null)
            throw new NoNullAllowedException("Request cannot be null");

        if (request.Email is null || request.Password is null)
            throw new AppException("Email or password cannot be null");

        var user = userDataAccess.GetByEmail(request.Email);
        if (user is null || !passwordHasher.Verify(request.Password, user.Password))
            throw new AppException("Incorrect email or password");

        user.Person = personDataAccess.GetById(user.PersonId);
        return user;
    }
}