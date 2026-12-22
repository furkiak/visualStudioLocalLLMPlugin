using System;
using System.ComponentModel.Design;
using System.Threading.Tasks;
using LLLMPluginModern.Core.Models;
using LLLMPluginModern.UI.Services;
using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Shell.Interop;

namespace LLLMPluginModern.VisualStudio
{
    /// <summary>Tools ▸ AI Assistant, the editor context menu entry and Ctrl+1.</summary>
    internal sealed class OpenAssistantCommand : IDisposable
    {
        public const int CommandId = 0x0100;
        public static readonly Guid CommandSet = new Guid("B51F9B79-13A2-4FA8-88D1-9BCCF6DE418D");

        private readonly AsyncPackage _package;
        private readonly AppServices _services;
        private readonly AssistantWindowHost _host;

        private OpenAssistantCommand(AsyncPackage package, AppServices services, OleMenuCommandService commandService)
        {
            _package = package;
            _services = services;
            _host = new AssistantWindowHost(services, ApplyAsync, ex => ActivityLog.TryLogError("LLLMPluginModern", ex.ToString()));
            commandService.AddCommand(new OleMenuCommand(Execute, new CommandID(CommandSet, CommandId)));
        }

        public static async Task<OpenAssistantCommand> InitializeAsync(AsyncPackage package, AppServices services)
        {
            await package.JoinableTaskFactory.SwitchToMainThreadAsync(package.DisposalToken);
            var commandService = await package.GetServiceAsync(typeof(IMenuCommandService)) as OleMenuCommandService
                                 ?? throw new InvalidOperationException("The menu command service is not available.");
            return new OpenAssistantCommand(package, services, commandService);
        }

        private void Execute(object sender, EventArgs e)
        {
            ThreadHelper.ThrowIfNotOnUIThread();

            try
            {
                VsHost.CaptureTheme();
                _host.Show(_services.Editor.GetActiveContext());
            }
            catch (Exception ex)
            {
                ActivityLog.LogError("LLLMPluginModern", ex.ToString());
                ShowMessage("Something went wrong:\n\n" + ex.Message, OLEMSGICON.OLEMSGICON_CRITICAL);
            }
        }

        /// <summary>Called on the assistant's thread; the edit itself runs on Visual Studio's.</summary>
        private async Task<string> ApplyAsync(EditorContext context, ApplyRequest request)
        {
            if (!context.IsAvailable)
                return "No editable document was open.";

            bool matchIndentation = _services.Settings.Load().MatchIndentation;
            return await _package.JoinableTaskFactory.RunAsync(async () =>
            {
                await _package.JoinableTaskFactory.SwitchToMainThreadAsync(_package.DisposalToken);
                string error = _services.Editor.Apply(context, request, matchIndentation);
                if (error == null)
                    System.Windows.Application.Current?.MainWindow?.Activate();
                return error;
            });
        }

        public void Dispose() => _host.Dispose();

        private void ShowMessage(string message, OLEMSGICON icon)
        {
            VsShellUtilities.ShowMessageBox(_package, message, "AI Assistant", icon, OLEMSGBUTTON.OLEMSGBUTTON_OK, OLEMSGDEFBUTTON.OLEMSGDEFBUTTON_FIRST);
        }
    }
}
