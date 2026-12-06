// Copyright (C) 2027 Antik Mozib. All rights reserved.

using Avalonia.Data.Converters;
using Avalonia.Media.Imaging;
using DupeClear.Core.Models;
using DupeClear.UI.Helpers;
using System;
using System.Collections.Concurrent;
using System.Globalization;

namespace DupeClear.UI.Converters;

public class FileImageToBitmapConverter : IValueConverter
{
    private static readonly ConcurrentDictionary<string, Bitmap?> Cache = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not FileImage image)
        {
            return null;
        }

        return Cache.GetOrAdd(image.CacheKey, _ => BitmapDecoder.Decode(image));
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
