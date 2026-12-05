// Copyright (C) 2027 Antik Mozib. All rights reserved.

using Avalonia;
using Avalonia.VisualTree;
using System.Collections.Generic;
using System.Linq;

namespace DupeClear.UI.Helpers;

public static class Extensions
{
    public static T? ParentOfType<T>(this Visual? visual) where T : Visual
    {
        if (visual == null)
        {
            return null;
        }

        var parent = visual.GetVisualParent();

        if (parent == null)
        {
            return null;
        }
        else if (parent.GetType() == typeof(T) || parent.GetType().IsSubclassOf(typeof(T)))
        {
            return (T)parent;
        }
        else
        {
            return ParentOfType<T>(parent);
        }
    }

    public static IEnumerable<T> ChildrenOfType<T>(this Visual? visual) where T : Visual
    {
        List<T> result = [];

        if (visual != null)
        {
            foreach (var item in visual.GetVisualChildren())
            {
                if (item != null)
                {
                    if (item.GetType() == typeof(T) || item.GetType().IsSubclassOf(typeof(T)))
                    {
                        result.Add((T)item);
                    }

                    if (item.GetVisualChildren().Any())
                    {
                        result.AddRange(ChildrenOfType<T>(item));
                    }
                }
            }
        }

        return result;
    }

    public static Point? GetRelativePosition(this Visual? visual, Visual? relativeTo)
    {
        if (visual == null || relativeTo == null)
        {
            return null;
        }

        var x = visual?.Bounds.X;
        var y = visual?.Bounds.Y;
        var current = visual;

        while (true)
        {
            var parent = current.ParentOfType<Visual>();

            x += parent?.Bounds.X;
            y += parent?.Bounds.Y;

            if (parent == null || parent?.GetType() == relativeTo?.GetType())
            {
                break;
            }

            current = parent;
        }

        if (x != null && y != null)
        {
            return new Point(x.Value, y.Value);
        }
        else
        {
            return null;
        }
    }
}