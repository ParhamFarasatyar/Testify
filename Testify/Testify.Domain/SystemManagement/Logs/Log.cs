using System;

namespace Testify.Domain.SystemManagement.Logs;

public class Log : IEntity
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public string Location { get; set; }
    public string Ip { get; set; }
    public string Description { get; set; }
    public string ExceptionType { get; set; }
    public string StackTrace { get; set; }
    public string RequestMethod { get; set; }
    public int? UserId { get; set; }
    public string UserAgent { get; set; }
}