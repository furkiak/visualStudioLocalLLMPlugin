using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using LLLMPluginModern.Core.Models;
using LLLMPluginModern.UI.Views;

namespace LLLMPluginModern.UI.Services
{
    /// <summary>
    /// Owns the assistant window and the UI thread it lives on. A modal window blocks Visual Studio, and a modeless one
    /// on Visual Studio's own thread loses keys such as Backspace, Enter and Ctrl+Z to the editor. A window with its own
    /// message loop has neither problem, and it stays responsive while Visual Studio is busy.
    /// </summary>
    public sealed class AssistantWindowHost : IDisposable
    {
        private readonly AppServices _services;
        private readonly Func<EditorContext, ApplyRequest, Task<string>> _apply;
        private readonly Action<Exception> _logError;
        private readonly object _gate = new object();
        private Dispatcher _dispatcher;
        private MainView _view;
        private bool _disposed;

        /// <param name="apply">Applies a result to the editor; returns null or an error message. Called on the window's thread.</param>
        public AssistantWindowHost(AppServices services, Func<EditorContext, ApplyRequest, Task<string>> apply, Action<Exception> logError)
        {
            _services = services ?? throw new ArgumentNullException(nameof(services));
            _apply = apply ?? throw new ArgumentNullException(nameof(apply));
            _logError = logError ?? throw new ArgumentNullException(nameof(logError));
        }

        /// <summary>Opens the window, or brings the open one to the front and hands it the new selection.</summary>
        public void Show(EditorContext context)
        {
            // Fire and forget: Visual Studio must never wait for the assistant's thread.
#pragma warning disable VSTHRD001, VSTHRD110
            GetDispatcher()?.BeginInvoke(new Action(() => ShowCore(context)));
#pragma warning restore VSTHRD001, VSTHRD110
        }

        private void ShowCore(EditorContext context)
        {
            if (_view == null)
            {
                var viewModel = _services.CreateMainViewModel(context);
                viewModel.ApplyHandler = _apply;
                var view = new MainView(viewModel);
                view.Closed += (s, e) => _view = null;
                view.Show();
                _view = view;
            }
            else
            {
                _view.Retarget(context);
                if (_view.WindowState == WindowState.Minimized)
                    SystemCommands.RestoreWindow(_view);
            }
            _view.Activate();
        }

        private Dispatcher GetDispatcher()
        {
            lock (_gate)
            {
                if (_disposed)
                    return null;
                if (_dispatcher != null)
                    return _dispatcher;

                using (var ready = new ManualResetEventSlim())
                {
                    var thread = new Thread(() =>
                    {
                        _dispatcher = Dispatcher.CurrentDispatcher;
                        // An unhandled exception on this thread would take Visual Studio down with it.
                        _dispatcher.UnhandledException += (s, e) =>
                        {
                            e.Handled = true;
                            _logError(e.Exception);
                        };
                        ready.Set();
                        Dispatcher.Run();
                    })
                    {
                        IsBackground = true,
                        Name = "AI Assistant UI"
                    };
                    thread.SetApartmentState(ApartmentState.STA);
                    thread.Start();
                    ready.Wait();
                }
                return _dispatcher;
            }
        }

        public void Dispose()
        {
            lock (_gate)
            {
                _disposed = true;
                _dispatcher?.BeginInvokeShutdown(DispatcherPriority.Normal);
            }
        }
    }
}
