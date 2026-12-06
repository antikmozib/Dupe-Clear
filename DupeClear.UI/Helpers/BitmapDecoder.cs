// Copyright (C) 2027 Antik Mozib. All rights reserved.

using Avalonia.Media.Imaging;
using DupeClear.Core.Models;
using System.IO;

namespace DupeClear.UI.Helpers;

public static class BitmapDecoder
{
    /// <summary>
    /// Gets the bitmap from the specified FileImage.
    /// </summary>
    public static Bitmap? Decode(FileImage? image)
    {
        if (image == null || image.Contents.Length == 0)
        {
            return null;
        }

        using var stream = new MemoryStream(image.Contents);

        return new Bitmap(stream);
    }
}
