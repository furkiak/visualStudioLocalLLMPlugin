using System;
using System.Windows;

namespace LLLMPluginModern.UI.Controls
{
    /// <summary>
    /// Keeps a window inside the screen. A 1080p laptop at 150% has 672 units of height left, at 200% only 492: a taller
    /// window hides the buttons at its bottom, and a larger minimum size does not let the user shrink it.
    /// </summary>
    public static class WindowFit
    {
        public static void Apply(Window window, Size workArea)
        {
            window.MinWidth = Math.Min(window.MinWidth, workArea.Width);
            window.MinHeight = Math.Min(window.MinHeight, workArea.Height);
            // NaN: the window takes the size of its content.
            if (!double.IsNaN(window.Width))
                window.Width = Math.Min(window.Width, Math.Max(window.MinWidth, workArea.Width * 0.95));
            if (!double.IsNaN(window.Height))
                window.Height = Math.Min(window.Height, Math.Max(window.MinHeight, workArea.Height * 0.92));
        }
    }
}
