using EndPoint.WebForm.Commons;

namespace EndPoint.WebForm.PageInfos;

public static class PageInfo
{
    public const string Base = "./";

    public static readonly PageInfoModel AccessDenied = new(Glossary.AccessDenied, Base + "AccessDenied.aspx");

    public static readonly PageInfoModel AddExam = new(Glossary.AddExam, Base + "AddExam.aspx");

    public static readonly PageInfoModel AddUser = new(Glossary.AddUser, Base + "AddUser.aspx");

    public static readonly PageInfoModel Admin = new(Glossary.Admin, Base + "Administrator.aspx");

    public static readonly PageInfoModel AttemptExam = new(Glossary.AttemptExam, Base + "AttemptExam.aspx?id={0}");

    public static readonly PageInfoModel EditExam = new(Glossary.EditExam, Base + "EditExam.aspx?id={0}");

    public static readonly PageInfoModel EditUser = new(Glossary.EditUser, Base + "EditUser.aspx?id={0}");

    public static readonly PageInfoModel Home = new(Glossary.Home, Base + "HomePage.aspx");

    public static readonly PageInfoModel Instructors = new(Glossary.Instructors, Base + "Instructors.aspx");

    public static readonly PageInfoModel Login = new(Glossary.Login, Base + "Login.aspx");

    public static readonly PageInfoModel Logs = new(Glossary.Logs, Base + "Logs.aspx");

    public static readonly PageInfoModel Register = new(Glossary.Register, Base + "Register.aspx");

    public static readonly PageInfoModel Students = new(Glossary.Students, Base + "Students.aspx");
}