using Testify.Domain.BaseInfo.Exams;
using Testify.Domain.BaseInfo.Users;

namespace Testify.Application.BaseInfos.ExamManagement.GetExamByToken;

public interface IGetExamByToken
{
    Response Execute(string token);

    public class Response
    {
        public int Id { get; set; }
        
        public string Title { get; set; }
        
        public string Description { get; set; }
        
        public string InstructorFullName { get; set; }
        
        public SkillLevel Difficulty { get; set; }
        
        public int Duration { get; set; }
        
        public int TotalScore { get; set; }
    }
}