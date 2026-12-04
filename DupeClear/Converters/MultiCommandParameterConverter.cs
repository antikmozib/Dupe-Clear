// Copyright (C) 2017-2025 Antik Mozib. All rights reserved.

using Avalonia.Data.Converters;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace DupeClear.UI.Converters;

public class MultiCommandParameterConverter : IMultiValueConverter
{
    public object? Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
    {
        return values;
    }
}
