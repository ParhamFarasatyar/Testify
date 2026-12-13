using System;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Security;
using Testify.Domain.BaseInfo.Users;

namespace EndPoint.WebForm.Helpers;

public static class AuthCookie
{
    private const string CookieName = "__Auth";
    
    private const int DefaultHours = 5;

    private const string Purpose = "EndPoint.WebForm.AuthCookie";

    private static readonly JavaScriptSerializer Serializer = new JavaScriptSerializer();

    public static void Set(CurrentUser user, int hours = DefaultHours)
    {
        if (user is null)
            throw new ArgumentNullException(nameof(user));

        if (hours <= 0)
            throw new ArgumentOutOfRangeException(nameof(hours));

        var context = HttpContext.Current;

        if (context is null)
            throw new InvalidOperationException("There is no HTTP context to write the cookie to.");

        var json = Serializer.Serialize(user);
        var protectedBytes = MachineKey.Protect(Encoding.UTF8.GetBytes(json), Purpose);

        var cookie = CreateCookie(Convert.ToBase64String(protectedBytes));
        cookie.Expires = DateTime.Now.AddHours(hours);

        context.Response.Cookies.Add(cookie);
    }

    public static CurrentUser Get()
    {
        var value = HttpContext.Current?.Request.Cookies[CookieName]?.Value;

        if (string.IsNullOrEmpty(value))
            return null;

        try
        {
            var jsonBytes = MachineKey.Unprotect(Convert.FromBase64String(value), Purpose);

            if (jsonBytes is null)
                return null;

            return Serializer.Deserialize<CurrentUser>(Encoding.UTF8.GetString(jsonBytes));
        }
        catch
        {
            return null;
        }
    }

    public static void Clear()
    {
        var context = HttpContext.Current;

        if (context is null)
            return;

        var cookie = CreateCookie(string.Empty);
        cookie.Expires = DateTime.Now.AddHours(-1);

        context.Response.Cookies.Add(cookie);
    }

    private static HttpCookie CreateCookie(string value) => new(CookieName, value)
    {
        Path = "/",
        HttpOnly = true,
        Secure = HttpContext.Current?.Request?.IsSecureConnection ?? false,
        SameSite = SameSiteMode.Lax
    };
}
