using System;
using Testify.Domain.BaseInfo.Questions;
using Testify.Domain.Exceptions;

namespace Testify.Application.BaseInfos.QuestionManagement.CreateQuestionOption;

public class CreateQuestionOption(IQuestionOptionDataAccess questionOptionDataAccess, IDb db) : ICreateQuestionOption
{
    public QuestionOption Respond(ICreateQuestionOption.Request request)
    {
        ValidateRequest(request);

        QuestionOption option = new QuestionOption
        {
            QuestionId = request.QuestionId,
            Content = request.Content,
            IsCorrect = request.IsCorrect
        };
        
        questionOptionDataAccess.Create(option);
        db.SaveChanges();

        return option;
    }

    private void ValidateRequest(ICreateQuestionOption.Request request)
    {
        if (request is null)
            throw new ArgumentNullException("Request cannot be null");

        if (request.QuestionId <= 0)
            throw new ArgumentOutOfRangeException("Invalid value for question");

        if (string.IsNullOrWhiteSpace(request.Content))
            throw new AppException("Content cannot be null or whitespace");
    }
}