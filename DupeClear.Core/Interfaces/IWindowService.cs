// Copyright (C) 2027 Antik Mozib. All rights reserved.

namespace DupeClear.Core.Interfaces;

public interface IWindowService
{
    void HideMaxMinButtons(IntPtr hWnd);

    void HideIcon(IntPtr hWnd);

    void ShowContextMenu(IntPtr hWnd, int offsetX, int offsetY);
}
