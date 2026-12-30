using System;
using System.Threading;
using System.Windows;
using LLLMPluginModern.UI.Controls;
using Xunit;

namespace LLLMPluginModern.Tests
{
    public class WindowFitTests
    {
        [Theory]
        [InlineData(1280, 672)] // 1920x1080 at 150%, minus the taskbar
        [InlineData(960, 492)]  // 1920x1080 at 200%
        public void A_window_that_is_too_large_is_made_to_fit(double width, double height) => OnUiThread(() =>
        {
            var window = new Window { Width = 1300, Height = 760, MinWidth = 560, MinHeight = 520 };
            WindowFit.Apply(window, new Size(width, height));
            Assert.True(window.Width <= width && window.MinWidth <= window.Width);
            Assert.True(window.Height <= height && window.MinHeight <= window.Height);
        });

        [Fact]
        public void A_window_that_fits_keeps_its_size() => OnUiThread(() =>
        {
            var window = new Window { Width = 640, Height = 760, MinWidth = 560, MinHeight = 520 };
            WindowFit.Apply(window, new Size(1920, 1032));
            Assert.Equal((640, 760, 560, 520), (window.Width, window.Height, window.MinWidth, window.MinHeight));
        });

        [Fact]
        public void A_window_sized_by_its_content_stays_that_way() => OnUiThread(() =>
        {
            var window = new Window { Width = 480, SizeToContent = SizeToContent.Height };
            WindowFit.Apply(window, new Size(960, 492));
            Assert.Equal(480, window.Width);
            Assert.True(double.IsNaN(window.Height));
        });

        private static void OnUiThread(Action test)
        {
            Exception error = null;
            var thread = new Thread(() =>
            {
                try { test(); }
                catch (Exception e) { error = e; }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();
            if (error != null)
                throw new Xunit.Sdk.XunitException(error.ToString());
        }
    }
}
