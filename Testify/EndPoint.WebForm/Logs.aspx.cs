using System;
using System.Linq;
using System.Web.UI.WebControls;
using EndPoint.WebForm.Commons;
using EndPoint.WebForm.ToastNotifications;
using Testify.Application.Common.GetPage;
using Testify.Application.SystemManagement.LogManagement.GetLogs;

namespace EndPoint.WebForm;

public partial class Logs : AdminBasePage
{
    public IGetLogs GetLogs { get; set; }
    public IGetPage GetPage { get; set; }

    private int CurrentPage
    {
        get => ViewState["CurrentPage"] is null ? 1 : (int)ViewState["CurrentPage"];
        set => ViewState["CurrentPage"] = value;
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CurrentPage = 1;
            LoadLogs();
        }
    }

    private void LoadLogs()
    {
        var response = GetPage.Respond(
            GetLogs.Respond().OrderByDescending(l => l.Date),
            new IGetPage.Request { PageNumber = CurrentPage });

        if (response is null)
        {
            Toast.Error(this, "Request failed.", 3000);
            return;
        }

        gvLogs.DataSource = response.Items.ToList();
        gvLogs.DataBind();

        CurrentPage = response.CurrentPage;

        lblLogsCount.Text = response.TotalCount.ToString();

        lblCurrentPage.Text = response.TotalPages == 0
            ? "Page 0 of 0"
            : $"Page {response.CurrentPage} of {response.TotalPages}";

        btnPrevious.Enabled = response.CurrentPage > 1;

        btnNext.Enabled = response.CurrentPage < response.TotalPages;
    }

    protected void gvLogs_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName != "Details")
            return;

        if (!int.TryParse(e.CommandArgument.ToString(), out var id))
            return;

        var log = GetLogs.Respond()
            .FirstOrDefault(l => l.Id == id);

        if (log == null)
            return;

        litDescription.Text = Server.HtmlEncode(log.Description);
        litExceptionType.Text = Server.HtmlEncode(log.ExceptionType);
        litStackTrace.Text = Server.HtmlEncode(log.StackTrace);
        litUserAgent.Text = Server.HtmlEncode(log.UserAgent);

        pnlDetails.CssClass = "modal-overlay active";
    }

    protected void btnPrevious_Click(object sender, EventArgs e)
    {
        if (CurrentPage > 1)
        {
            CurrentPage--;
            LoadLogs();
        }
    }

    protected void btnNext_Click(object sender, EventArgs e)
    {
        if (btnNext.Enabled)
        {
            CurrentPage++;
            LoadLogs();
        }
    }

    protected void btnClose_Click(object sender, EventArgs e)
    {
        pnlDetails.CssClass = "modal-overlay";
    }
}
