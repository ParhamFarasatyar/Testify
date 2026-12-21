using Testify.Domain.BaseInfo.Users;

namespace EndPoint.WebForm.Cookies;

public class CurrentUser
{
    public int UserId { get; set; }

    public Role Role { get; set; }

    public string FullName { get; set; }

    public static CurrentUser From(User user)
    {
        return new CurrentUser
        {
            UserId = user.Id,
            Role = user.Role,
            FullName = $"{user.Person.FirstName} {user.Person.LastName}".Trim()
        };
    }
}