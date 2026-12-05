// Copyright (C) 2026 Antik Mozib. All rights reserved.

using DupeClear.Core.Models.Finder;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace DupeClear.Core.Helpers;

public static class Extensions
{
    public static FinderOption AddOption(this FinderOption option, FinderOption flag)
    {
        if (!option.HasFlag(flag))
        {
            option |= flag;
        }

        return option;
    }

    public static FinderOption RemoveOption(this FinderOption option, FinderOption flag)
    {
        if (option.HasFlag(flag))
        {
            option &= ~flag;
        }

        return option;
    }

    public static bool HasOption(this FinderOption option, FinderOption flag) => option.HasFlag(flag);

    public static string? ConvertLengthToString(this long? length)
    {
        if (length == null)
        {
            return null;
        }
        else
        {
            return length.Value.ConvertLengthToString();
        }
    }

    public static string ConvertLengthToString(this long length)
    {
        if (length > 1000 * 1000 * 1000)
        {
            return $"{length / (double)(1024 * 1024 * 1024):N3} GB";
        }
        else if (length > 1000 * 1000)
        {
            return $"{length / (double)(1024 * 1024):N2} MB";
        }
        else if (length > 1000)
        {
            return $"{length / (double)1024:N0} KB";
        }
        else
        {
            return $"{length:N0} B";
        }
    }

    public static string ConvertMillisecondsToString(this double milliseconds)
    {
        var ts = TimeSpan.FromMilliseconds(milliseconds);
        var hr = ts.Hours;
        var min = ts.Minutes;
        var sec = ts.Seconds;

        if (hr > 0)
        {
            return $"{hr}h {min}m";
        }
        else if (min > 0)
        {
            return $"{min}m";
        }
        else
        {
            return $"{sec}s";
        }
    }

    public static string ConvertMillisecondsToString(this long milliseconds) => ConvertMillisecondsToString(Convert.ToDouble(milliseconds));

    public static void ForEach<T>(this IEnumerable<T> collection, Action<T> action)
    {
        foreach (var item in collection)
        {
            action(item);
        }
    }

    public static Exception? GetInnermostException(this Exception exception)
    {
        Exception? ie = exception;
        if (ie == null)
        {
            return null;
        }
        else if (ie.InnerException == null)
        {
            return ie;
        }
        else
        {
            return ie.InnerException.GetInnermostException();
        }
    }

    public static bool IsSameAsOrSubdirectoryOf(this string? current, string? compareAgainst)
    {
        if (!string.IsNullOrEmpty(current) && !string.IsNullOrEmpty(compareAgainst))
        {
            var dir = string.Concat(Path
                .GetFullPath(current)
                .TrimEnd(Path.DirectorySeparatorChar)
                .Append(Path.DirectorySeparatorChar));
            var parentDir = string.Concat(Path
                .GetFullPath(compareAgainst)
                .TrimEnd(Path.DirectorySeparatorChar)
                .Append(Path.DirectorySeparatorChar));

            return dir.StartsWith(parentDir, StringComparison.OrdinalIgnoreCase);
        }

        return false;
    }
}
