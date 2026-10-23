using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Threading;
using AdonisUI.Controls;
using ValorantPorting.AppUtils;
using ValorantPorting.Services;
using MessageBox = AdonisUI.Controls.MessageBox;
using MessageBoxImage = AdonisUI.Controls.MessageBoxImage;

namespace ValorantPorting;

public partial class App
{
    public static readonly DirectoryInfo AssetsFolder = new(Path.Combine(Directory.GetCurrentDirectory(), "Assets"));
    public static readonly DirectoryInfo ExportsFolder = new(Path.Combine(Directory.GetCurrentDirectory(), "Exports"));
    public static readonly DirectoryInfo DataFolder = new(Path.Combine(Directory.GetCurrentDirectory(), ".data"));

    public static readonly Random RandomGenerator = new();

    [DllImport("kernel32")]
    private static extern bool AllocConsole();

    [DllImport("kernel32")]
    private static extern bool FreeConsole();

    // started by the updater: the main window confirms the update once it's up
    public static bool StartedAfterUpdate { get; private set; }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        StartedAfterUpdate = Services.UpdateService.StartedAfterUpdate(e.Args);
        AllocConsole();

        // (and watched for game files that fail to read: new mappings are looked for, see UedbMappings.CheckAfterReadError)
        Log.Logger = new LoggerConfiguration().WriteTo.Console()
            .WriteTo.Sink(new Services.Endpoints.ReadErrorWatch(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Mappings")))
            .CreateLogger();

        AssetsFolder.Create();
        ExportsFolder.Create();
        DataFolder.Create();

        // the files this app brings built in: the animation DLL next to it, the add-on zip for installing by hand
        Services.BlenderAddonInstaller.EnsureNatives();
        Services.BlenderAddonInstaller.WriteManualZip();

        AppSettings.DirectoryPath.Create();
        AppSettings.Load();

        if (AppSettings.Current.DiscordRPC == ERichPresenceAccess.Always) DiscordService.Initialize();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        base.OnExit(e);
        FreeConsole();
        AppSettings.Save();
    }

    private void OnUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        Log.Error("{0}", e.Exception);

        var messageBox = new MessageBoxModel
        {
            Caption = "An unhandled exception has occurred",
            Icon = MessageBoxImage.Error,
            Text = e.Exception.Message,
            Buttons = new[] { MessageBoxButtons.Ok() }
        };
        MessageBox.Show(messageBox);

        e.Handled = true;
    }
}