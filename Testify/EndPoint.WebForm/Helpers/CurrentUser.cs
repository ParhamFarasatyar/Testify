using Testify.Domain.BaseInfo.Users;

namespace EndPoint.WebForm.Helpers;

public class CurrentUser
{
    public int UserId { get; set; }

    public Role Role { get; set; }

    public string FullName { get; set; }
}
