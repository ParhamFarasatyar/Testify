using System.Collections.Generic;
using PracticeProject.Domain.BaseInfo.Exams;
using PracticeProject.Domain.BaseInfo.Users;

namespace PracticeProject.Domain.BaseInfo.Questions;

public class Question : IEntity
{
    public int Id { get; set; }
    
    public int ExamId { get; set; }
    
    public Exam  Exam { get; set; }
    
    public int InstructorId { get; set; }
    
    public User Instructor { get; set; }
    
    public string Title { get; set; }
    
    public string Content { get; set; }
    
    public int Grade { get; set; }
    
    public List<QuestionOption> Options { get; set; }
}