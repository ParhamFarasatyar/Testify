using System.Linq;
using Testify.Domain.SystemManagement.Logs;

namespace Testify.Application.SystemManagement.LogManagement.GetLogs;

public interface IGetLogs
{
    IQueryable<Log> Respond();
}