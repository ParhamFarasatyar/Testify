using System.Linq;
using Testify.Application;
using Testify.Application.BaseInfos;
using Testify.Domain.SystemManagement.Logs;

namespace Testify.Persistence.DataAccess.SystemManagement.LogManagement;

public class LogDataAccess(IDb db) : ILogDataAccess
{
    public void Create(Log log)
    {
        db.Add(log);
    }

    public IQueryable<Log> GetLogs()
    {
        return db.Query<Log>();
    }
}