using System;
using EndPoint.WebForm.Commons;
using EndPoint.WebForm.Cookies;
using Testify.Application.BaseInfos.UserManagement.GetUserById;

namespace EndPoint.WebForm;

public partial class Students : StudentBasePage
{
    private int CurrentPage
    {
        get => ViewState["CurrentPage"] is null ? 1 : (int)ViewState["CurrentPage"];
        set => ViewState["CurrentPage"] = value;
    }
    
    public IGetUserById GetUserById { get; set; }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
            CurrentPage = 1;

        // The students table is not loaded from the database yet.
        lblCurrentPage.Text = "Page 0 of 0";
        btnPrevious.Enabled = false;
        btnNext.Enabled = false;
    }

    protected void btnProfile_Click(object sender, EventArgs e)
    {
        TryCatchException(() =>
        {
            var user = GetUserById.Execute(AuthCookie.Get().UserId);

            pnlProfile.Visible = true;
            lblProfileFullName.Text = AuthCookie.Get().FullName;
            lblProfileEmail.Text = user.Email;
            lblProfileLevel.Text = user.SkillLevel.ToString();
            lblProfileXp.Text = user.TotalXp.ToString();
        }, this);
    }

    protected void btnCloseProfile_Click(object sender, EventArgs e)
    {
        pnlProfile.Visible = false;
    }

    protected void btnJoinExam_Click(object sender, EventArgs e)
    {
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
    }

    protected void btnPrevious_Click(object sender, EventArgs e)
    {
        if (CurrentPage > 1) CurrentPage--;
    }

    protected void btnNext_Click(object sender, EventArgs e)
    {
        if (btnNext.Enabled) CurrentPage++;
    }
}