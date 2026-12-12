using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SupermarketPOS.BusinessLogic.Services;
using SupermarketPOS.DataAccess.Context;
using SupermarketPOS.DataAccess.Repositories;
using SupermarketPOS.Domain.Entities;

namespace SupermarketPOS.WinForms;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();

        // Setup Dependency Injection
        var services = new ServiceCollection();

        // Register DbContext
        services.AddDbContext<PosDbContext>(options =>
            options.UseSqlServer("Data Source=(localdb)\\mssqllocaldb;Initial Catalog=SupermarketPOS;Integrated Security=true;"));

        // Register Business Services
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IBarcodeParsingService, BarcodeParsingService>();
        services.AddScoped<IInventoryService, InventoryService>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped<IShiftService, ShiftService>();
        services.AddScoped<IPosService, PosService>();
        services.AddScoped<IReportingService, ReportingService>();
        services.AddScoped<IAuthenticationService, AuthenticationService>();
        services.AddScoped<IBackupService>(_ => new BackupService("Data Source=(localdb)\\mssqllocaldb;Initial Catalog=SupermarketPOS;Integrated Security=true;"));
        services.AddSingleton<ILicenseService, LicenseService>();
        services.AddTransient<LoginForm>();
        services.AddTransient<LicenseForm>();
        services.AddTransient<ReceiptPrinter>();

        var serviceProvider = services.BuildServiceProvider();

        // Initialize Database
        using (var scope = serviceProvider.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<PosDbContext>();
            dbContext.Database.Migrate();
        }

        using (var loginScope = serviceProvider.CreateScope())
        {
            var login = loginScope.ServiceProvider.GetRequiredService<LoginForm>();
            if (login.ShowDialog() != DialogResult.OK || login.AuthenticatedUser is null)
                return;

            using var appScope = serviceProvider.CreateScope();
            var dashboard = new MainDashboardForm(
                appScope.ServiceProvider,
                login.AuthenticatedUser,
                appScope.ServiceProvider.GetRequiredService<IShiftService>());
            Application.Run(dashboard);
        }

        using var backupScope = serviceProvider.CreateScope();
        backupScope.ServiceProvider.GetRequiredService<IBackupService>().CreateBackupAsync().GetAwaiter().GetResult();
    }    
}