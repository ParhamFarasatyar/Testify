using System;
using System.Data;
using Testify.Application.BaseInfos.Security;
using Testify.Domain.BaseInfo.Persons;
using Testify.Domain.BaseInfo.Users;
using Testify.Domain.Exceptions;

namespace Testify.Application.BaseInfos.UserManagement.UpdateUser;

public class UpdateUser(
    IUserDataAccess userDataAccess,
    IDb db,
    IPasswordHasher passwordHasher,
    IPersonDataAccess personDataAccess
) : IUpdateUser
{
    public User Execute(IUpdateUser.Request request)
    {
        ValidateRequest(request);

        var user = userDataAccess.GetById(request.Id);
        user.Person = personDataAccess.GetById(user.PersonId);

        if (user is null)
            throw new AppException($"No user found with ID {request.Id}");

        if (userDataAccess.ExistsByEmail(request.Email, request.Id))
            throw new AppException("Email already exists.");

        string validPassword;
        if (!string.IsNullOrWhiteSpace(request.Password))
        {
            if (passwordHasher.Verify(request.Password, user.Password))
                validPassword = user.Password;
            else
                validPassword = passwordHasher.Hash(request.Password);
        }
        else
        {
            validPassword = user.Password;
        }

        user.Person.FirstName = request.FirstName ?? user.Person.FirstName;
        user.Person.LastName = request.LastName ?? user.Person.LastName;
        user.Person.Age = request.Age ?? user.Person.Age;
        user.Person.Gender = request.Gender ?? user.Person.Gender;
        user.Role = request.Role ?? user.Role;
        user.Email = request.Email ?? user.Email;
        user.Password = validPassword;

        userDataAccess.Update(user);
        personDataAccess.Update(user.Person);
        db.SaveChanges();

        return user;
    }

    private void ValidateRequest(IUpdateUser.Request request)
    {
        if (request is null)
            throw new NoNullAllowedException("Request cannot be null");

        if (request.Age != null)
            if (request.Age < 18 || request.Age > 80)
                throw new AppException("Age must be higher than 18 and lower than 80");

        if (request.Id <= 0)
            throw new AppException("ID cannot be zero or negative");

        if (request.Role != null)
            if (!Enum.IsDefined(typeof(Role), request.Role))
                throw new AppException("Invalid user role");

        if (request.Gender != null)
            if (!Enum.IsDefined(typeof(Gender), request.Gender))
                throw new AppException("Invalid user gender");
    }
}