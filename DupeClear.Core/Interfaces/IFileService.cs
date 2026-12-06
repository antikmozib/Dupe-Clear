// Copyright (C) 2027 Antik Mozib. All rights reserved.

using DupeClear.Core.Models;

namespace DupeClear.Core.Interfaces;

public interface IFileService
{
    /// <summary>
    /// Gets the platform-specific name of the Recycle Bin, e.g. "Trash" in Linux.
    /// </summary>
    string RecycleBinLabel { get; }

    void LaunchFile(string? fileName);

    void LaunchUrl(string? url);

    void LaunchContainingDirectory(string? fileName);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="fileName"></param>
    /// <returns><see langword="true"/> if the file was deleted or didn't exist; <see langword="false"/> otherwise</returns>
    bool MoveToRecycleBin(string? fileName);

    string GetFileDescription(string? fileName);

    FileImage? GetPreview(string? fileName);

    FileImage? GetFolderIcon(string? directoryName);

    FileImage? GetFileIcon(string? fileName);
}
