using System;
using System.Collections.Generic;

namespace Testify.Application.BaseInfos.ExamAttemptsManagement.GetExamAttemptById;

public interface IGetExamAttemptById
{
    Response Execute(Request request);

    public class Request
    {
        public int AttemptId { get; set; }

        public int StudentId { get; set; }
    }

    public class Response
    {
        public int AttemptId { get; set; }

        public string ExamTitle { get; set; }

        public string InstructorFullName { get; set; }

        public DateTime Date { get; set; }

        public int EarnedScore { get; set; }

        public int TotalScore { get; set; }

        public int Rate { get; set; }

        public List<AnswerItem> Answers { get; set; }
    }

    public class AnswerItem
    {
        public string QuestionTitle { get; set; }

        public string SelectedOption { get; set; }

        public bool IsCorrect { get; set; }
    }
}
