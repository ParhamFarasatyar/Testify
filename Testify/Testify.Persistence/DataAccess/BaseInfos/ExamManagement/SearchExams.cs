using System.Linq;
using Testify.Application;
using Testify.Application.BaseInfos.ExamManagement.SearchExams;
using Testify.Domain.BaseInfo.Exams;

namespace Testify.Persistence.DataAccess.BaseInfos.ExamManagement;

public class SearchExams(IDb db) : ISearchExams
{
    public IQueryable<Exam> Respond(ISearchExams.Request request)
    {
        return Respond(request, db.Query<Exam>());
    }

    private IQueryable<Exam> Respond(ISearchExams.Request request, IQueryable<Exam> items)
    {
        if (request is null)
            return items;

        if (request.Id.HasValue)
            items = items.Where(e => e.Id == request.Id);

        if (request.InstructorId.HasValue)
            items = items.Where(e => e.InstructorId == request.InstructorId);

        if (request.KeyWords is not null)
            items = items.Where(e => 
                request.KeyWords.Any(keyword => 
                    e.Title.Contains(keyword) 
                    || e.Description.Contains(keyword)));

        return items;
    }
}