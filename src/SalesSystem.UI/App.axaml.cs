using System;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Application.Auth;
using SalesSystem.Infrastructure;
using SalesSystem.Infrastructure.Persistence;
using SalesSystem.UI.ViewModels;
using SalesSystem.UI.Views;

namespace SalesSystem.UI;

public partial class App : Avalonia.Application
{
    public static IServiceProvider? Services { get; private set; }

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
            .AddEnvironmentVariables()
            .Build();

        var services = new ServiceCollection();
        services.AddInfrastructure(configuration);

        Services = services.BuildServiceProvider();

        using (var scope = Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            try
            {
                db.Database.OpenConnection();
                Console.WriteLine("Conexión a PostgreSQL exitosa.");
                db.Database.CloseConnection();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al conectar a PostgreSQL:");
                Console.WriteLine(ex.Message);
                if (ex.InnerException != null)
                    Console.WriteLine("Detalle: " + ex.InnerException.Message);
            }
        }

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            void ShowLogin()
            {
                var scope = Services!.CreateScope();
                var authService = scope.ServiceProvider.GetRequiredService<AuthService>();

                var loginWindow = new LoginWindow();
                loginWindow.DataContext = new LoginViewModel(authService, () =>
                {
                    scope.Dispose();

                    var mainWindow = new MainWindow
                    {
                        DataContext = new MainViewModel()
                    };

                    desktop.MainWindow = mainWindow;
                    mainWindow.Show();
                    loginWindow.Close();
                });

                desktop.MainWindow = loginWindow;
                loginWindow.Show();
            }

            ShowLogin();
        }

        base.OnFrameworkInitializationCompleted();
    }
}