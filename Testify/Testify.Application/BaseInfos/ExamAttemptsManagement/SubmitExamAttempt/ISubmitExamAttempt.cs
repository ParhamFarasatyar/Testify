using System.Collections.Generic;

namespace Testify.Application.BaseInfos.ExamAttemptsManagement.SubmitExamAttempt;

public interface ISubmitExamAttempt
{
    Response Execute(Request request);

    public class Request
    {
        public int ExamId { get; set; }

        public int StudentId { get; set; }

        public List<AnswerItem> Answers { get; set; }
    }

    public class AnswerItem
    {
        public int QuestionId { get; set; }

        public int? OptionId { get; set; }
    }

    public class Response
    {
        public int AttemptId { get; set; }

        public int EarnedScore { get; set; }

        public int TotalScore { get; set; }
    }
}
