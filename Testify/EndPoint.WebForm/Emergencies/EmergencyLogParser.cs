using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Testify.Application.SystemManagement.LogManagement.CreateLog;

namespace EndPoint.WebForm.Emergencies;

public static class EmergencyLogParser
{
    private static readonly string[] FieldNames =
    {
        "Date",
        "Location",
        "IP",
        "Description",
        "ExceptionType",
        "StackTrace",
        "RequestMethod",
        "UserID",
        "UserAgent"
    };
    
    public static ICreateLog.Request ParseLog(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
            return null;

        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        string currentKey = null;

        using (var reader = new StringReader(content))
        {
            string line;

            while ((line = reader.ReadLine()) is not null)
            {
                if (line == "EMERGENCY LOG")
                    break;
                
                if (line == "----------------------------------------" ||
                    line == "========================================")
                    continue;

                int separatorIndex = line.IndexOf(':');

                string key = separatorIndex > 0 ? line.Substring(0, separatorIndex) : null;

                bool isField = key is not null 
                               && Array.Exists(FieldNames,
                                   field => field.Equals(key, StringComparison.OrdinalIgnoreCase));

                if (isField)
                {
                    currentKey = key;
                    
                    values[currentKey] = line.Substring(separatorIndex + 1).Trim();
                }
                else if (currentKey is not null)
                {
                    values[currentKey] += Environment.NewLine + line;
                }
            }
        }

        string GetValue(string key)
        {
            if (!values.TryGetValue(key, out string value) || string.IsNullOrWhiteSpace(value))
                return null;

            return value.Trim();
        }

        return new ICreateLog.Request
        {
            Date = DateTime.TryParse(
                GetValue("Date"),
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime date) ? date : null,
            Location = Cut(GetValue("Location"), 2000),
            Ip = Cut(GetValue("IP"), 45),
            Description = GetValue("Description"),
            ExceptionType = Cut(GetValue("ExceptionType"), 500),
            StackTrace = GetValue("StackTrace"),
            RequestMethod = Cut(GetValue("RequestMethod"), 10),
            UserId = int.TryParse(
                GetValue("UserID"),
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out int userId) ? userId : null,
            UserAgent = Cut(GetValue("UserAgent"), 1000)
        };
    }

    private static string Cut(string value, int maxLength)
    {
        if (value is null || value.Length <= maxLength)
            return value;

        return value.Substring(0, maxLength);
    }
}