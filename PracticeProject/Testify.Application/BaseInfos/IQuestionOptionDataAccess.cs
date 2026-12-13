using Testify.Domain.BaseInfo.Questions;

namespace Testify.Application.BaseInfos;

public interface IQuestionOptionDataAccess
{
    void Create(QuestionOption questionOption);
}