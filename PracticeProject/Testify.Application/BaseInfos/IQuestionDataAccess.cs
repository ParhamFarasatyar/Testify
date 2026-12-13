using Testify.Domain.BaseInfo.Questions;

namespace Testify.Application.BaseInfos;

public interface IQuestionDataAccess
{
    void Create(Question question);
}