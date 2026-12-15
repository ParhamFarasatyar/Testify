using System;

namespace Testify.Application.BaseInfos.ExamManagement.DeleteExam;

public class DeleteExam(IExamDataAccess examDataAccess, IDb db) : IDeleteExam
{
    public void Execute(int examId)
    {
        if (examId <= 0)
            throw new ArgumentOutOfRangeException("Invalid Exam ID");
        
        examDataAccess.DeleteById(examId);
        db.SaveChanges();
    }
}