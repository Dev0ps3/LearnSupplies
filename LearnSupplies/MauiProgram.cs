using Microsoft.Extensions.Logging;
using LearnSupplies.Views;
using LearnSupplies.ViewModels;
using LearnSupplies.Services;

namespace LearnSupplies
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();

            // Inside your CreateMauiApp method
            builder.Services.AddSingleton<AppShellViewModel>();
            builder.Services.AddSingleton<AppShell>();
            builder.Services.AddSingleton<App>();

            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<POSPage>();
            builder.Services.AddTransient<POSViewModel>();

            // The ViewModel
            builder.Services.AddTransient<AdminViewModel>();
            // The Pages
            builder.Services.AddTransient<AdminPage>();
            builder.Services.AddTransient<CategoryManagementPage>();
            builder.Services.AddTransient<ProductManagementPage>();
            builder.Services.AddTransient<ReportsPage>();

            builder.Services.AddSingleton<DatabaseService>(); // The "Fake" version for now
            builder.Services.AddTransient<CategoryViewModel>();
#endif

            return builder.Build();
        }
    }
}
