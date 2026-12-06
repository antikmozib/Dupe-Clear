// Copyright (C) 2027 Antik Mozib. All rights reserved.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace DupeClear.Native.Windows.Interop
{
    [StructLayout(LayoutKind.Sequential)]
    internal struct NativeSize
    {
        public int Width { get; set; }

        public int Height { get; set; }
    }
}
