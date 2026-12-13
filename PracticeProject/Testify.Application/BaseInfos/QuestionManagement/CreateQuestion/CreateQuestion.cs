using System;
using System.Linq;
using Testify.Domain.BaseInfo.Questions;
using Testify.Domain.Exceptions;

namespace Testify.Application.BaseInfos.QuestionManagement.CreateQuestion;

public class CreateQuestion(IQuestionDataAccess questionDataAccess, IDb db) : ICreateQuestion
{
    public Question Respond(ICreateQuestion.Request request)
    {
        ValidateRequest(request);

        Question question = new Question
        {
            ExamId = request.ExamId,
            Title = request.Title,
            Content = request.Content,
            Grade = request.Grade,
            Options = request.Options
        };
        
        questionDataAccess.Create(question);
        db.SaveChanges();

        return question;
    }

    private void ValidateRequest(ICreateQuestion.Request request)
    {
        if (request is null)
            throw new ArgumentNullException("Request cannot be null");

        if (request.ExamId <= 0)
            throw new ArgumentOutOfRangeException("Invalid value for exam ID");

        if (string.IsNullOrWhiteSpace(request.Title)
            || string.IsNullOrWhiteSpace(request.Content))
            throw new AppException("Title or content cannot be null or whitespace");

        if (request.Grade <= 0)
            throw new AppException("Grade must be a number grater than zero");

        if (request.Options.Count != 4)
            throw new AppException("Question's options count must be exactly four items");

        if (request.Options.Count(o => o.IsCorrect) != 1)
            throw new AppException("Exactly one option must be marked as correct.");
    }
}