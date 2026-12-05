// Copyright (C) 2027 Antik Mozib. All rights reserved.

using System.Drawing.Imaging;
using System.Runtime.Versioning;

namespace DupeClear.Native.Windows.ImageService;

[SupportedOSPlatform("windows")]
internal static class ImageExtensions
{
    public static byte[]? ToPng(this System.Drawing.Bitmap? bitmap)
    {
        if (bitmap == null)
        {
            return null;
        }

        try
        {
            try
            {
                bitmap.SetResolution(96, 96);
            }
            catch (ArgumentException)
            {
                // Leave DPI untouched
            }

            using var stream = new MemoryStream();
            bitmap.Save(stream, ImageFormat.Png);

            return stream.ToArray();
        }
        finally
        {
            bitmap.Dispose();
        }
    }
}
