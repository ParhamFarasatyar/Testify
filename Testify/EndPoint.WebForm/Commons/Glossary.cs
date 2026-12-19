using EndPoint.WebForm.PageInfo;

namespace EndPoint.WebForm.Commons;

public static class Glossary
{
    public static PageInfoModel AccessDenied() => new ("Access Denied Page", "./AccessDenied.aspx");
    
    public static PageInfoModel AddExam() => new ("Add Exam Page", "./AddExam.aspx");
    
    public static PageInfoModel AddUser() => new ("Add User Page", "./AddUser.aspx");
    
    public static PageInfoModel Admin() => new ("Admin Page", "./Administrator.aspx");
    
    public static PageInfoModel EditExam() => new ("Edit Exam Page", "./EditExam.aspx?id={0}");
    
    public static PageInfoModel EditUser() => new ("Edit User Page", "./EditUser.aspx?id={0}");
    
    public static PageInfoModel Home() => new ("Home Page", "./HomePage.aspx");
    
    public static PageInfoModel Instructors() => new ("Instructors Page", "./Instructors.aspx");
    
    public static PageInfoModel Login() => new ("Login Page", "./Login.aspx");
    
    public static PageInfoModel Logs() => new ("Logs Page", "./Logs.aspx");
    
    public static PageInfoModel Register() => new ("Register Page", "./Register.aspx");
    
    public static PageInfoModel Students() => new ("Students Page", "./Students.aspx");
}