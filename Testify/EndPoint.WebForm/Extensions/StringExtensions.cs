using System;

namespace EndPoint.WebForm.Extensions;

public static class StringExtensions
{
    public static string Format(this string str, params object[] args)
    {
        return String.Format(str, args);
    }
}