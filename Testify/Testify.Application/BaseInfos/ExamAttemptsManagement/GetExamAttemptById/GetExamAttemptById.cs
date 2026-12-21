using System;
using System.Linq;
using Testify.Domain.Exceptions;

namespace Testify.Application.BaseInfos.ExamAttemptsManagement.GetExamAttemptById;

public class GetExamAttemptById(
    IExamAttemptDataAccess examAttemptDataAccess,
    IAnswerDataAccess answerDataAccess) : IGetExamAttemptById
{
    public IGetExamAttemptById.Response Execute(IGetExamAttemptById.Request request)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));

        if (request.AttemptId <= 0)
            throw new AppException("Attempt not found.");

        var attempt = examAttemptDataAccess.GetAll()
            .SingleOrDefault(item => item.Id == request.AttemptId && item.StudentId == request.StudentId);

        if (attempt is null)
            throw new AppException("Attempt not found.");

        var answers = answerDataAccess.GetByExamAttemptId(attempt.Id)
            .ToList()
            .Select(answer => new IGetExamAttemptById.AnswerItem
            {
                QuestionTitle = answer.QuestionTitle ?? "-",
                SelectedOption = answer.SelectedOption,
                IsCorrect = answer.IsCorrect
            }).ToList();

        return new IGetExamAttemptById.Response
        {
            AttemptId = attempt.Id,
            ExamTitle = attempt.ExamTitle,
            InstructorFullName = attempt.InstructorFullName,
            Date = attempt.Date,
            EarnedScore = attempt.EarnedScore,
            TotalScore = attempt.TotalScore,
            Rate = attempt.Rate,
            Answers = answers
        };
    }
}
