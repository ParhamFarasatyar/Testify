using System;
using System.Web;
using System.Web.UI;

namespace EndPoint.WebForm.ToastNotifications;

public enum MessageTypes
{
    Success,
    Error,
    Info
}

public static class Toast
{
    public static void Success(Page page, string message, int duration = 4000)
    {
        Show(page, message, MessageTypes.Success, duration);
    }

    public static void Error(Page page, string message, int duration = 4000)
    {
        Show(page, message, MessageTypes.Error, duration);
    }

    public static void Info(Page page, string message, int duration = 4000)
    {
        Show(page, message, MessageTypes.Info, duration);
    }

    private static void Show(Page page, string message, MessageTypes type, int duration)
    {
        if (page is null)
            throw new ArgumentNullException(nameof(page));

        if (duration < 0)
            throw new ArgumentOutOfRangeException(nameof(duration));

        string encodedMessage = HttpUtility.JavaScriptStringEncode(message ?? string.Empty);
        string script = $"Toast.{type.ToString().ToLowerInvariant()}(\"{message}\", {duration});";
        string key = "Toast_" + Guid.NewGuid().ToString("N");

        if (ScriptManager.GetCurrent(page) is not null)
            ScriptManager.RegisterStartupScript(page, page.GetType(), key, script, true);
        else
            page.ClientScript.RegisterStartupScript(page.GetType(), key, script, true);
    }
}