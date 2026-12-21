using System;
using System.Collections.Generic;
using System.Linq;
using Testify.Application.BaseInfos.ExamManagement.GetExamById;
using Testify.Domain.Exceptions;

namespace Testify.Application.BaseInfos.ExamAttemptsManagement.GetExamAttemptById;

public class GetExamAttemptById(
    IExamAttemptDataAccess examAttemptDataAccess,
    IAnswerDataAccess answerDataAccess,
    IGetExamById getExamById,
    IUserDataAccess userDataAccess,
    IPersonDataAccess personDataAccess) : IGetExamAttemptById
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

        var exam = getExamById.Execute(attempt.ExamId);
        var instructorUser = userDataAccess.GetById(exam.InstructorId);

        if (instructorUser is null)
            throw new AppException("Instructor not found.");

        var instructor = personDataAccess.GetById(instructorUser.PersonId);

        var answers = answerDataAccess.GetByExamAttemptId(attempt.Id)
            .ToList()
            .Select(answer =>
            {
                var question = exam.Questions.SingleOrDefault(item => item.Id == answer.QuestionId);
                var option = question?.Options
                    .SingleOrDefault(item => item.Id == answer.QuestionOptionId);

                return new IGetExamAttemptById.AnswerItem
                {
                    QuestionTitle = question?.Title ?? "-",
                    SelectedOption = option?.Content,
                    IsCorrect = option?.IsCorrect == true
                };
            }).ToList();

        return new IGetExamAttemptById.Response
        {
            AttemptId = attempt.Id,
            ExamTitle = exam.Title,
            InstructorFullName = $"{instructor.FirstName} {instructor.LastName}".Trim(),
            Date = attempt.Date,
            EarnedScore = attempt.EarnedScore,
            TotalScore = exam.TotalScore > 0 ? exam.TotalScore : exam.Questions.Sum(question => question.Grade),
            Rate = exam.Rate,
            Answers = answers
        };
    }
}
