using System.Linq;
using Testify.Domain.BaseInfo.Exams;

namespace Testify.Application.BaseInfos.ExamManagement.SearchExams;

public interface ISearchExams
{
    IQueryable<Exam> Respond(Request request);
    
    public class Request
    {
        public int? Id { get; set; }
        
        public int? InstructorId { get; set; }
        
        public string[] KeyWords { get; set; }
    }
}