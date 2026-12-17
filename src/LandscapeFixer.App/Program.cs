using LandscapeFixer.App.Ui;

namespace LandscapeFixer.App;

static class Program
{
    // --autostart: press Generate as soon as the window is up, with the saved settings, then close.
    // Exit code 0 = done, 1 = stopped on an error, 2 = the settings don't allow a run (see autostart.log).
    internal static bool AutoStart { get; private set; }

    [STAThread]
    static int Main(string[] args)
    {
        AutoStart = args.Any(a => string.Equals(a, "--autostart", StringComparison.OrdinalIgnoreCase));
        var exitCode = 0;
        try
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Dpi.Init();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.ThreadException += (_, e) => Crash(e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (_, e) => Crash(e.ExceptionObject as Exception);

            // the MO2 instance this copy belongs to, if any, decides which settings file is used
            var store = new SettingsStore(Mo2Detect.Detect());
            Loc.Load(store.Load().UiLanguage);

            // a language change rebuilds the window in place
            bool again;
            do
            {
                using var form = new MainForm(store);
                Application.Run(form);
                again = form.RelaunchRequested;
                exitCode = form.ExitCode;
            } while (again);
        }
        catch (Exception e)
        {
            Crash(e);
        }
        return exitCode;
    }

    static void Crash(Exception? e)
    {
        try
        {
            var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "LandscapeFixer");
            Directory.CreateDirectory(folder);
            File.AppendAllText(Path.Combine(folder, "app-crash.log"), $"{DateTime.Now:s} {e}\r\n\r\n");
            // otherwise the log of the previous unattended run stays and still reads "exit code 0"
            if (AutoStart)
                File.WriteAllText(Path.Combine(folder, "autostart.log"), $"{DateTime.Now:s} exit code 1\r\nLandscape Fixer stopped on an error (see app-crash.log):\r\n\r\n{e}");
        }
        catch (Exception log) when (log is IOException or UnauthorizedAccessException) { }

        // nobody is there to close a message box on an unattended run
        if (!AutoStart)
            MessageBox.Show($"Landscape Fixer stopped on an error:\r\n\r\n{e?.Message}", "Landscape Fixer", MessageBoxButtons.OK, MessageBoxIcon.Error);
        Environment.Exit(1);
    }
}
