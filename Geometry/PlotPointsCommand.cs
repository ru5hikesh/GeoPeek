using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Shell.Interop;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Task = System.Threading.Tasks.Task;

namespace Geometry
{
    /// <summary>
    /// Command handler
    /// </summary>
    internal sealed class PlotPointsCommand
    {
        /// <summary>
        /// Command ID.
        /// </summary>
        public const int CommandIdPoints = 0x0100;
        public const int CommandIdLines = 0x0101;

        /// <summary>
        /// Command menu group (command set GUID).
        /// </summary>
        public static readonly Guid CommandSet = new Guid("dd44f812-b77b-439b-a148-d5a7c4e8148b");

        const string PythonExe = @"C:\tools\plotenv\Scripts\python.exe";
        const string ScriptPath = @"C:\tools\plot.py";
        const string Mode = "lines"; // change to "points" for dots


        /// <summary>
        /// VS Package that provides this command, not null.
        /// </summary>
        private readonly AsyncPackage package;

        /// <summary>
        /// Initializes a new instance of the <see cref="PlotPointsCommand"/> class.
        /// Adds our command handlers for menu (commands must exist in the command table file)
        /// </summary>
        /// <param name="package">Owner package, not null.</param>
        /// <param name="commandService">Command service to add command to, not null.</param>
        private PlotPointsCommand(AsyncPackage package, OleMenuCommandService commandService)
        {
            this.package = package ?? throw new ArgumentNullException(nameof(package));
            commandService = commandService ?? throw new ArgumentNullException(nameof(commandService));

            commandService.AddCommand(new MenuCommand((s, e) => Run("points"), new CommandID(CommandSet, CommandIdPoints)));
            commandService.AddCommand(new MenuCommand((s, e) => Run("lines"), new CommandID(CommandSet, CommandIdLines)));
        }

        /// <summary>
        /// Gets the instance of the command.
        /// </summary>
        public static PlotPointsCommand Instance
        {
            get;
            private set;
        }

        /// <summary>
        /// Gets the service provider from the owner package.
        /// </summary>
        private Microsoft.VisualStudio.Shell.IAsyncServiceProvider ServiceProvider
        {
            get
            {
                return this.package;
            }
        }

        /// <summary>
        /// Initializes the singleton instance of the command.
        /// </summary>
        /// <param name="package">Owner package, not null.</param>
        public static async Task InitializeAsync(AsyncPackage package)
        {
            // Switch to the main thread - the call to AddCommand in PlotPointsCommand's constructor requires
            // the UI thread.
            await ThreadHelper.JoinableTaskFactory.SwitchToMainThreadAsync(package.DisposalToken);

            OleMenuCommandService commandService = await package.GetServiceAsync(typeof(IMenuCommandService)) as OleMenuCommandService;
            Instance = new PlotPointsCommand(package, commandService);
        }

        /// <summary>
        /// This function is the callback used to execute the command when the menu item is clicked.
        /// See the constructor to see how the menu item is associated with this function using
        /// OleMenuCommandService service and MenuCommand class.
        /// </summary>
        /// <param name="sender">Event sender.</param>
        /// <param name="e">Event args.</param>

        private void Run(string mode)
        {
            ThreadHelper.ThrowIfNotOnUIThread();

            string text = Clipboard.GetText();
            if (string.IsNullOrWhiteSpace(text)) return;

            var num = @"-?\d+(?:\.\d+)?(?:[eE][-+]?\d+)?";
            var tuple = new Regex(@"\(\s*(" + num + @")\s*,\s*(" + num + @")\s*,\s*(" + num + @")\s*\)");

            var rows = new List<List<(double X, double Y)>>();
            foreach (var line in text.Split('\n'))
            {
                var pts = tuple.Matches(line).Cast<Match>()
                    .Select(m => (
                        double.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture),
                        double.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture)))
                    .ToList();
                if (pts.Count > 0) rows.Add(pts);
            }
            if (rows.Count == 0) return;

            new PlotForm(mode, rows).Show();   // non-modal; UI thread is fine
        }
    }
}
