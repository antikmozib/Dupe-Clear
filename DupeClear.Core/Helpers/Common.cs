// Copyright (C) 2017-2025 Antik Mozib. All rights reserved.

using DupeClear.Core.Models.Events;
using System;
using System.IO;
using System.Threading.Tasks;

namespace DupeClear.Core.Helpers;

public static class Common
{
    public delegate Task<string?> FilePickerDelegate(string? title);

    public delegate Task<string?> FileSaverDelegate(string? title, string? fileName);

    public delegate void FindWithinSearchResultsSearchPerformedEventHandler(object? sender, FindWithinSearchResultsSearchPerformedEventArgs e);

    public static string GetAppUserDataDirectory()
    {
        return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), Constants.UserDataDirectoryName);
    }
}
