using System;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Application.Auth;
using SalesSystem.Application.Interfaces;
using SalesSystem.Application.Sales;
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
            var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
            
            try
            {
                db.Database.OpenConnection();
                Console.WriteLine("Conexión a PostgreSQL exitosa.");
                db.Database.CloseConnection();
                
                DbSeeder.SeedUsersAsync(db, passwordHasher).GetAwaiter().GetResult();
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
                    var currentUser = Services!.GetRequiredService<ICurrentUserService>();
                    var permissionGuard = scope.ServiceProvider.GetRequiredService<PermissionGuard>();
                    var barcodeParser = scope.ServiceProvider.GetRequiredService<BarcodeParserService>();
                    var saleService = scope.ServiceProvider.GetRequiredService<SaleService>();

                    var mainWindow = new MainWindow();
                    mainWindow.DataContext = new MainViewModel(
                        currentUser,
                        authService,
                        permissionGuard,
                        () =>
                        {
                            scope.Dispose();
                            ShowLogin();
                            mainWindow.Close();
                        },
                        barcodeParser,
                        saleService);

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