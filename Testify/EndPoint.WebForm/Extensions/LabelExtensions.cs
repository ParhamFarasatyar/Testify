using System.Drawing;
using System.Web.UI.WebControls;

namespace EndPoint.WebForm.Extensions;

public static class LabelExtensions
{
    public static void ShowError(this Label label, string message)
    {
        label.ForeColor = Color.Red;
        label.Text = message;
    }
}