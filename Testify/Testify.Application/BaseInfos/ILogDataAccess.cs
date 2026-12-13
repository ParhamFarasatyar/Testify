using System.Linq;
using Testify.Domain.SystemManagement.Logs;

namespace Testify.Application.BaseInfos;

public interface ILogDataAccess
{
    void Create(Log log);
    IQueryable<Log> GetLogs();
}