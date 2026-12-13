using Testify.Domain.BaseInfo.Persons;
using Testify.Domain.BaseInfo.Users;

namespace Testify.Application.BaseInfos.UserManagement.CreateUser;

public interface ICreateUser
{
    User Execute(Request request);

    class Request
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
        public Gender Gender { get; set; }
        public Role Role { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }
}