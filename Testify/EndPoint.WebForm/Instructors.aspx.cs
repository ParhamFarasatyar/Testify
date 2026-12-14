using System;
using EndPoint.WebForm.Helpers;

namespace EndPoint.WebForm;

public partial class Instructors : InstructorBasePage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            SessionToast.ShowSessionMessage(this);
        }
    }

    protected void btnProfile_Click(object sender, EventArgs e)
    {
        
    }

    protected void btnCloseProfile_Click(object sender, EventArgs e)
    {
        
    }
    
    protected void btnCreateExam_Click(object sender, EventArgs e)
    {
        RedirectTo("./AddExam.aspx");
    }
    protected void btnDeleteExam_Click(object sender, EventArgs e)
    {
    }

    protected void btnEditExam_Click(object sender, EventArgs e)
    {
        
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        
    }

    protected void btnAddExam_Click(object sender, EventArgs e)
    {
        RedirectTo("~/AddExam.aspx");
    }
    
    protected void btnPrevious_Click(object sender, EventArgs e)
    {
    }

    protected void btnNext_Click(object sender, EventArgs e)
    {
        
    }
}