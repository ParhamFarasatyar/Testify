using System;
using System.Collections.Generic;
using System.Linq;
using Testify.Application.BaseInfos.ExamAttemptsManagement.CheckStudentExamAttempt;
using Testify.Application.BaseInfos.ExamManagement;
using Testify.Application.BaseInfos.ExamManagement.GetExamById;
using Testify.Domain.BaseInfo.Answers;
using Testify.Domain.BaseInfo.ExamAttempts;
using Testify.Domain.BaseInfo.Persons;
using Testify.Domain.BaseInfo.Users;
using Testify.Domain.Exceptions;

namespace Testify.Application.BaseInfos.ExamAttemptsManagement.SubmitExamAttempt;

public class SubmitExamAttempt(
    IGetExamById getExamById,
    IExamAttemptDataAccess examAttemptDataAccess,
    ICheckStudentExamAttempt checkStudentExamAttempt,
    IDb db) : ISubmitExamAttempt
{
    private const int MidLevelXp = 10;
    private const int AdvancedXp = 20;

    public ISubmitExamAttempt.Response Execute(ISubmitExamAttempt.Request request)
    {
        ValidateRequest(request);

        var exam = getExamById.Execute(request.ExamId);

        var check = checkStudentExamAttempt.Execute(new ICheckStudentExamAttempt.Request
        {
            ExamId = exam.Id,
            StudentId = request.StudentId
        });

        if (check.HasAttempted)
            throw new AppException("You have already attempted this exam.");

        var student = db.Set<User>().SingleOrDefault(user => user.Id == request.StudentId);

        if (student is null)
            throw new AppException("Student not found.");

        var studentLevel = student.SkillLevel ?? SkillLevel.Beginner;

        if (exam.Difficulty > studentLevel)
            throw new AppException($"You cannot attempt this exam. It needs {exam.Difficulty} level or higher.");

        var submittedAnswers = request.Answers ?? new List<ISubmitExamAttempt.AnswerItem>();
        var answers = new List<Answer>();
        var earnedScore = 0;
        var incorrectAnswers = 0;

        foreach (var question in exam.Questions)
        {
            var submitted = submittedAnswers.SingleOrDefault(answer => answer.QuestionId == question.Id);
            var optionId = submitted?.OptionId;

            if (optionId.HasValue && question.Options.All(option => option.Id != optionId.Value))
                optionId = null;

            var selectedOption = optionId.HasValue
                ? question.Options.Single(option => option.Id == optionId.Value)
                : null;

            if (selectedOption is not null && selectedOption.IsCorrect)
                earnedScore += question.Grade;
            else if (selectedOption is not null)
                incorrectAnswers++;

            answers.Add(new Answer
            {
                QuestionId = question.Id,
                QuestionOptionId = optionId,
                QuestionTitle = question.Title,
                SelectedOption = selectedOption?.Content,
                IsCorrect = selectedOption?.IsCorrect == true
            });
        }

        if (exam.HasNegativePoint &&
            exam.IncorrectAnswersPerNegativePoint is > 0 &&
            incorrectAnswers > 0)
            earnedScore -= incorrectAnswers / exam.IncorrectAnswersPerNegativePoint.Value;

        if (earnedScore < 0)
            earnedScore = 0;

        var totalScore = exam.TotalScore > 0
            ? exam.TotalScore
            : exam.Questions.Sum(question => question.Grade);

        var attempt = new ExamAttempt
        {
            StudentId = request.StudentId,
            ExamId = exam.Id,
            ExamTitle = exam.Title,
            InstructorFullName = GetInstructorFullName(exam.InstructorId),
            TotalScore = totalScore,
            Rate = exam.Rate,
            EarnedScore = earnedScore,
            Date = DateTime.UtcNow,
            Answers = answers
        };

        examAttemptDataAccess.Create(attempt);

        AddStudentXp(request.StudentId, earnedScore);
        InstructorRatingCalculator.Recalculate(db, exam.InstructorId);

        db.SaveChanges();

        return new ISubmitExamAttempt.Response
        {
            AttemptId = attempt.Id,
            EarnedScore = earnedScore,
            TotalScore = totalScore
        };
    }

    private string GetInstructorFullName(int instructorId)
    {
        var instructor = (from user in db.Set<User>()
                          join person in db.Set<Person>() on user.PersonId equals person.Id
                          where user.Id == instructorId
                          select person).SingleOrDefault();

        if (instructor is null)
            return string.Empty;

        return $"{instructor.FirstName} {instructor.LastName}".Trim();
    }

    private void AddStudentXp(int studentId, int earnedScore)
    {
        var student = db.Set<User>().SingleOrDefault(user => user.Id == studentId);

        if (student is null)
            return;

        student.TotalXp = (student.TotalXp ?? 0) + earnedScore;
        student.SkillLevel = ResolveLevel(student.TotalXp.Value);
    }

    private static SkillLevel ResolveLevel(int totalXp)
    {
        if (totalXp >= AdvancedXp)
            return SkillLevel.Advanced;

        if (totalXp >= MidLevelXp)
            return SkillLevel.MidLevel;

        return SkillLevel.Beginner;
    }

    private static void ValidateRequest(ISubmitExamAttempt.Request request)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));

        if (request.ExamId <= 0)
            throw new AppException("Exam not found.");

        if (request.StudentId <= 0)
            throw new AppException("Student not found.");
    }
}
