// Copyright (C) 2026 Antik Mozib. All rights reserved.

using System;
using System.IO;
using System.Threading.Tasks;

namespace DupeClear.Core.Helpers;

public static class Common
{
    public delegate Task<string?> FilePickerDelegate(string? title);

    public delegate Task<string?> FileSaverDelegate(string? title, string? fileName);

    public static string GetAppUserDataDirectory()
    {
        return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), Constants.UserDataDirectoryName);
    }
}
