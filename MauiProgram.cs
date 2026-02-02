using Microsoft.Extensions.Logging;
using PsychiApp.Stores;
using PsychiApp.Views;
using Syncfusion.Maui.Core.Hosting;

namespace PsychiApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureSyncfusionCore()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });
            builder.Services.AddSingleton<MentalHealthSurveyStore>();
            builder.Services.AddTransient<PsychiApp.Views.HappinessCheckPage>();
            builder.Services.AddTransient<Suicide8QPage>();
            builder.Services.AddTransient<MentalHealthResultPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
