namespace Testify.Application.BaseInfos.ExamManagement.RateExam;

public interface IRateExam
{
    void Execute(Request request);

    public class Request
    {
        public int ExamId { get; set; }

        public int Rate { get; set; }
    }
}
