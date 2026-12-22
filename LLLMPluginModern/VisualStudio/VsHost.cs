using System;
using Microsoft.VisualStudio.PlatformUI;
using Microsoft.VisualStudio.Shell;

namespace LLLMPluginModern.VisualStudio
{
    internal static class VsHost
    {
        private static volatile bool _isDark = true;

        /// <summary>The Visual Studio theme as of the last <see cref="CaptureTheme"/>; safe to read from any thread.</summary>
        public static bool IsDarkTheme() => _isDark;

        /// <summary>Reads the current color theme. Must be called on the UI thread.</summary>
        public static void CaptureTheme()
        {
            ThreadHelper.ThrowIfNotOnUIThread();
            _isDark = ReadIsDark();
        }

        private static bool ReadIsDark()
        {
            try
            {
                var color = VSColorTheme.GetThemedColor(EnvironmentColors.ToolWindowBackgroundColorKey);
                return (color.R * 299 + color.G * 587 + color.B * 114) / 1000 < 128;
            }
            catch (Exception)
            {
                return true;
            }
        }
    }
}
