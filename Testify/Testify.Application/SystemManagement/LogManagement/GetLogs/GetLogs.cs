using System.Linq;
using Testify.Domain.SystemManagement.Logs;
using Testify.Application.BaseInfos;

namespace Testify.Application.SystemManagement.LogManagement.GetLogs;

public class GetLogs(ILogDataAccess logDataAccess) : IGetLogs
{
    public IQueryable<Log> Respond()
    {
        return logDataAccess.GetLogs();
    }
}