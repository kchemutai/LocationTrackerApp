using Microsoft.Extensions.Logging;
using LocationTrackerApp.Services;
using LocationTrackerApp.ViewModels;
using LocationTrackerApp.Views;

namespace LocationTrackerApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiMaps()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Register services
        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "locations.db3");
        builder.Services.AddSingleton<DatabaseService>(s => new DatabaseService(dbPath));
        builder.Services.AddSingleton<ILocationService, LocationService>();
        
        // Register ViewModels and Views
        builder.Services.AddSingleton<MainViewModel>();
        builder.Services.AddSingleton<MainPage>();

        return builder.Build();
    }
}