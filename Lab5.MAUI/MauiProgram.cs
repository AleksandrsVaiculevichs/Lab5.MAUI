using Lab5.MAUIData.Interfaces;
using Lab5.MAUIData.Services;
using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;
using MauiApp2.ViewModels;
using Lab5.MAUI.ViewModels;

namespace Lab5.MAUI
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

            builder.Services.AddScoped<IBasketApiClient, BasketApiClient>();
            builder.Services.AddScoped<IDataRepository, ApiDataRepository>();

            builder.Services.AddSingleton<MainPageViewModel>();
            builder.Services.AddSingleton<ProductsPageViewModel>();
            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddSingleton<ProductsPage>();


#if DEBUG
            builder.Logging.AddDebug();
#endif
            return builder.Build();
        }
    }
}