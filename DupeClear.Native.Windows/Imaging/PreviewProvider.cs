// Copyright (C) 2026 Antik Mozib. All rights reserved.

using DupeClear.Native.Windows.Interop;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace DupeClear.Native.Windows.Imaging;

[SupportedOSPlatform("windows")]
internal static class PreviewProvider
{
    #region Public Members

    public static System.Drawing.Bitmap? GetBitmap(string fileName, int width, int height, PreviewOption options)
    {
        var hBitmap = GetHBitmap(Path.GetFullPath(fileName), width, height, options);
        if (hBitmap != null)
        {
            try
            {
                return GetBitmapFromHBitmap(hBitmap);
            }
            finally
            {
                Gdi32.DeleteObject(hBitmap.Value);
            }
        }

        return null;
    }

    #endregion // Public Members

    #region Private Members

    private const string IShellItem2Guid = "7E9FB0D3-919F-4307-AB2E-9B1860310C93";

    private static System.Drawing.Bitmap? GetBitmapFromHBitmap(IntPtr? nativeHBitmap)
    {
        if (nativeHBitmap != null)
        {
            var bitmap = System.Drawing.Image.FromHbitmap(nativeHBitmap.Value);
            if (System.Drawing.Image.GetPixelFormatSize(bitmap.PixelFormat) < 32)
            {
                return bitmap;
            }

            using (bitmap)
            {
                return CreateAlphaBitmap(bitmap, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            }
        }

        return null;
    }

    private static unsafe System.Drawing.Bitmap CreateAlphaBitmap(System.Drawing.Bitmap srcBitmap, System.Drawing.Imaging.PixelFormat targetPixelFormat)
    {
        var result = new System.Drawing.Bitmap(srcBitmap.Width, srcBitmap.Height, targetPixelFormat);
        var bmpBounds = new System.Drawing.Rectangle(0, 0, srcBitmap.Width, srcBitmap.Height);
        var srcData = srcBitmap.LockBits(bmpBounds, System.Drawing.Imaging.ImageLockMode.ReadOnly, srcBitmap.PixelFormat);
        var destData = result.LockBits(bmpBounds, System.Drawing.Imaging.ImageLockMode.ReadOnly, targetPixelFormat);
        var srcDataPtr = (byte*)srcData.Scan0;
        var destDataPtr = (byte*)destData.Scan0;
        try
        {
            for (var y = 0; y <= srcData.Height - 1; y++)
            {
                for (var x = 0; x <= srcData.Width - 1; x++)
                {
                    var position = srcData.Stride * y + 4 * x;
                    var position2 = destData.Stride * y + 4 * x;
                    Msvcrt.memcpy(destDataPtr + position2, srcDataPtr + position, 4);
                }
            }
        }
        finally
        {
            srcBitmap.UnlockBits(srcData);
            result.UnlockBits(destData);
        }

        return result;
    }

    private static IntPtr? GetHBitmap(string fileName, int width, int height, PreviewOption options)
    {
        var shellItem2Guid = new Guid(IShellItem2Guid);
        var retCode = Shell32.SHCreateItemFromParsingName(fileName, IntPtr.Zero, ref shellItem2Guid, out var nativeShellItem);
        if (retCode != 0)
        {
            return null;
        }

        var nativeSize = new NativeSize
        {
            Width = width,
            Height = height
        };

        var hResult = ((IShellItemImageFactory)nativeShellItem).GetImage(nativeSize, options, out var hBitmap);
        Marshal.ReleaseComObject(nativeShellItem);
        if (hResult == HResult.Ok)
        {
            return hBitmap;
        }

        return null;
    }

    #endregion // Private Members
}
