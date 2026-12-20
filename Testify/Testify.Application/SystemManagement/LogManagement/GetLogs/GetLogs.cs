using System.Linq;
using Testify.Application.BaseInfos;
using Testify.Domain.SystemManagement.Logs;

namespace Testify.Application.SystemManagement.LogManagement.GetLogs;

public class GetLogs(ILogDataAccess logDataAccess) : IGetLogs
{
    public IQueryable<Log> Respond()
    {
        return logDataAccess.GetLogs();
    }
}