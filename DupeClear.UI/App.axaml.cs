// Copyright (C) 2017-2025 Antik Mozib. All rights reserved.

using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;
using DupeClear.Core.Helpers;
using DupeClear.Native;
using DupeClear.UI.ViewModels;
using DupeClear.UI.Views;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using static DupeClear.Core.Helpers.Common;

namespace DupeClear.UI;

public partial class App : Application
{
    public App()
    {
#if DEBUG
        var debugLoggerConfig = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .WriteTo.File(Path.Combine(GetAppUserDataDirectory(), "logs", "log.txt"))
            .CreateLogger();

        Log.Logger = debugLoggerConfig;
#endif
    }

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        var collection = new ServiceCollection();
        if (OperatingSystem.IsWindows())
        {
            collection.AddSingleton<IWindowService, Native.Windows.WindowService>();
            collection.AddSingleton<IFileService, Native.Windows.FileService>();
        }
        else if (OperatingSystem.IsLinux())
        {
            collection.AddSingleton<IFileService, Native.Linux.FileService>();
        }

        collection.AddTransient<MainView>();
        collection.AddTransient<MainViewModel>();

        var services = collection.BuildServiceProvider();
        var mainView = services.GetRequiredService<MainView>();
        var mainViewModel = services.GetRequiredService<MainViewModel>();
        mainView.DataContext = mainViewModel;

        DupeClear.UI.Resources.Resources.Culture = new System.Globalization.CultureInfo("en");

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var mainWindow = new MainWindow();
            mainWindow.Content = mainView;
            desktop.MainWindow = mainWindow;

            if (desktop.Args != null && desktop.Args.Length > 0)
            {
                Task.Run(async () => await mainViewModel.ImportAsync(desktop.Args.FirstOrDefault()));
            }
        }
        else if (ApplicationLifetime is ISingleViewApplicationLifetime singleViewPlatform)
        {
            singleViewPlatform.MainView = mainView;
        }

        base.OnFrameworkInitializationCompleted();
    }
}
