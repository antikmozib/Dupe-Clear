// Copyright (C) 2027 Antik Mozib. All rights reserved.

using System.Runtime.InteropServices;

namespace DupeClear.Native.Windows.Interop;

internal static class Msvcrt
{
    [DllImport("msvcrt.dll", CallingConvention = CallingConvention.Cdecl)]
    public static extern unsafe IntPtr memcpy(void* dst, void* src, UIntPtr count);
}
