using System;
using System.Web.UI;
using EndPoint.WebForm.Commons;

namespace EndPoint.WebForm;

public partial class Students : StudentBasePage
{
    private int CurrentPage
    {
        get => ViewState["CurrentPage"] is null ? 1 : (int)ViewState["CurrentPage"];
        set => ViewState["CurrentPage"] = value;
    }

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
        
    }

    protected void btnCloseProfile_Click(object sender, EventArgs e)
    {
        
    }

    protected void btnJoinExam_Click(object sender, EventArgs e)
    {
        
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        
    }
    
    protected void btnPrevious_Click(object sender, EventArgs e)
    {
        if (CurrentPage > 1)
        {
            CurrentPage--;
        }
    }

    protected void btnNext_Click(object sender, EventArgs e)
    {
        if (btnNext.Enabled)
        {
            CurrentPage++;
        }
    }
}