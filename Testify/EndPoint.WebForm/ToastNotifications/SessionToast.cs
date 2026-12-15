using System;
using System.Web;
using System.Web.UI;

namespace EndPoint.WebForm.ToastNotifications;

public static class SessionToast
{
    public static void SetSessionMessage(string message, MessageTypes type = MessageTypes.Info)
    {
        var context = HttpContext.Current;
        if (context is null)
            throw new InvalidOperationException("There is no HTTP context to write the cookie to.");
        
        context.Session["ToastContext"] = new ToastContext
        {
            Message = message,
            Type = type
        };
    }

    public static void ShowSessionMessage(Page page)
    {
        if (page.Session["ToastContext"] is ToastContext toastContext)
        {
            switch (toastContext.Type)
            {
                case (MessageTypes.Success):
                    Toast.Success(page, toastContext.Message, 3000);
                    break;
                
                case (MessageTypes.Error):
                    Toast.Error(page, toastContext.Message, 3000);
                    break;
                
                case (MessageTypes.Info):
                    Toast.Info(page, toastContext.Message, 3000);
                    break;
            }
            
            page.Session.Clear();
        }
    }
}