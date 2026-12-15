using System;

namespace Testify.Application.SystemManagement.LogManagement.CreateLog;

public interface ICreateLog
{
    void Execute(Request request);

    public class Request
    {
        public DateTime? Date { get; set; }
        public string Location { get; set; }
        public string Ip { get; set; }
        public string Description { get; set; }
        public string ExceptionType { get; set; }
        public string StackTrace { get; set; }
        public string RequestMethod { get; set; }
        public int? UserId { get; set; }
        public string UserAgent { get; set; }
    }
}