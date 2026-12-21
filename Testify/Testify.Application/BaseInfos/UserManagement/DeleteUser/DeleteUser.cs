using System.Data;
using System.Linq;
using Testify.Domain.BaseInfo.Exams;
using Testify.Domain.Exceptions;

namespace Testify.Application.BaseInfos.UserManagement.DeleteUser;

public class DeleteUser(IUserDataAccess userDataAccess, IDb db, IPersonDataAccess personDataAccess) : IDeleteUser
{
    public void Execute(IDeleteUser.Request request)
    {
        if (request is null)
            throw new NoNullAllowedException("Request cannot be null");

        if (request.UserId <= 0 || request.PersonId <= 0)
            throw new AppException("User ID and Person ID cannot be zero or negative.");

        if (db.Set<Exam>().Any(exam => exam.InstructorId == request.UserId && exam.Attempts.Any()))
            throw new AppException("Cannot delete a user who has exams with student attempts.");

        userDataAccess.Delete(request.UserId);
        personDataAccess.Delete(request.PersonId);
        db.SaveChanges();
    }
}