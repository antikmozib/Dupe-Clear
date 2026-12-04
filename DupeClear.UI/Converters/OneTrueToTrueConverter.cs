// Copyright (C) 2017-2025 Antik Mozib. All rights reserved.

using Avalonia.Data.Converters;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace DupeClear.UI.Converters;

public class OneTrueToTrueConverter : IMultiValueConverter
{
    public object? Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
    {
        return values.Any(x =>
        {
            if (x is bool boolVal)
            {
                return boolVal == true;
            }

            return false;
        });
    }
}
