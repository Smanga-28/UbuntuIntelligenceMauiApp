using Microsoft.Extensions.Logging;
using Ubuntu_Intelli_Compass.ViewModels;
using Ubuntu_Intelli_Compass.Views;
using Ubuntu_Intelli_Compass.Services;
using Ubuntu_Intelli_Compass.Services.Interfaces;

namespace Ubuntu_Intelli_Compass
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

#endif
            builder.Services.AddSingleton<IPinHasher, PinHasher>();
            builder.Services.AddTransient<PreLoadPage>();
            builder.Services.AddTransient<PreLoadViewModel>();
            builder.Services.AddSingleton<AppShell>();
            builder.Services.AddSingleton<UbuntuDatabaseService>();
            builder.Services.AddSingleton<IFilePickerService, FilePickerService>();
            builder.Services.AddSingleton<ICsvImportService, CsvImportService>();
            builder.Services.AddTransient<RegisterViewModel>();
            builder.Services.AddTransient<RegisterPage>();
            builder.Services.AddTransient<CreatePinPage>();
            builder.Services.AddTransient<CreatePinViewModel>();
            builder.Services.AddTransient<UserConsentViewModel>();
            builder.Services.AddTransient<UserConsentPage>();
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<ConnectAccountPage>();
            builder.Services.AddTransient<ConnectAccountViewModel>();
            builder.Services.AddTransient<DashboardPage>();
            builder.Services.AddTransient<DashboardViewModel>();
            builder.Services.AddTransient<MainPage>();

            return builder.Build();
        }
    }
}
