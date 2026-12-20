using System;
using System.IO;
using System.Linq;
using Testify.Domain.BaseInfo.Exams;
using Testify.Domain.BaseInfo.Users;
using Testify.Domain.Exceptions;

namespace Testify.Application.BaseInfos.ExamManagement.CreateExam;

public class CreateExam(IExamDataAccess examDataAccess, IDb db) : ICreateExam
{
    public Exam Respond(ICreateExam.Request request)
    {
        ValidateRequest(request);

        var exam = new Exam
        {
            InstructorId = request.InstructorId,
            State = request.State,
            Title = request.Title,
            Description = request.Description,
            Difficulty = request.Difficulty,
            Questions = request.Questions,
            TimeLimit = request.TimeLimit,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            HasNegativePoint = request.HasNegativePoint,
            IncorrectAnswersPerNegativePoint = request.IncorrectAnswersPerNegativePoint,
            Rate = 0
        };
        exam.TotalScore = exam.Questions.Sum(q => q.Grade);

        examDataAccess.Create(exam);
        db.SaveChanges();

        return exam;
    }

    private void ValidateRequest(ICreateExam.Request request)
    {
        if (request is null)
            throw new ArgumentNullException("Request cannot be null");

        if (request.InstructorId <= 0)
            throw new ArgumentOutOfRangeException("Incorrect ID for instructor");

        if (request.State.GetType() != typeof(ExamState)
            || request.Difficulty.GetType() != typeof(SkillLevel))
            throw new InvalidDataException("Invalid type for exam's state or difficulty");

        if (string.IsNullOrWhiteSpace(request.Title))
            throw new AppException("Title cannot be null");

        if (request.Title.Length > 50
            || (request.Description is not null && request.Description.Length > 150))
            throw new AppException("Title or description field exceed the maximum allowed length.");

        if (request.Questions is null || !request.Questions.Any())
            throw new AppException("At least one question for exam is required");

        if (request.TimeLimit <= 0
            || (request.HasNegativePoint && request.IncorrectAnswersPerNegativePoint <= 0))
            throw new AppException(
                "Time limit or incorrect answer per negative point must be a number greater than zero");
    }
}