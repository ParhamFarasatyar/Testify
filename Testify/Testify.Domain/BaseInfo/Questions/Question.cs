using System.Collections.Generic;
using Testify.Domain.BaseInfo.Answers;
using Testify.Domain.BaseInfo.Exams;

namespace Testify.Domain.BaseInfo.Questions;

public class Question : IEntity
{
    public Question()
    {
        Options = new List<QuestionOption>();
        Answers = new List<Answer>();
    }
    
    public int Id { get; set; }
    
    public int ExamId { get; set; }
    
    public Exam  Exam { get; set; }
    
    public string Title { get; set; }
    
    public string Content { get; set; }
    
    public int Grade { get; set; }
    
    public List<QuestionOption> Options { get; set; }

    public List<Answer> Answers { get; set; }
}