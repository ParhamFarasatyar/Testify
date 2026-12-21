namespace Testify.Application.BaseInfos.ExamAttemptsManagement.CheckStudentExamAttempt;

public interface ICheckStudentExamAttempt
{
    Response Execute(Request request);

    public class Request
    {
        public int ExamId { get; set; }

        public int StudentId { get; set; }
    }

    public class Response
    {
        public bool HasAttempted { get; set; }
    }
}
