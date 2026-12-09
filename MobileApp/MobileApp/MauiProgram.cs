using Microsoft.Extensions.Logging;
using MobileApp.Services;
using MobileApp.ViewModels;
using MobileApp.Views;

namespace MobileApp;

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

		builder.Services.AddHttpClient<ApiService>(client =>
		{
			client.BaseAddress = new Uri("http://10.0.2.2:5136/"); // IP-Adresse um BackEnd-Host(Mac) über einen Android Emulator zu erreichen.
            Console.WriteLine("HttpClient für ApiService hier erreichbar: http://10.0.2.2:5136/");
        });

        builder.Services.AddTransient<IApiService>(provider => provider.GetRequiredService<ApiService>());

        builder.Services.AddSingleton<IUserDialogService, UserDialogService>();
		builder.Services.AddSingleton<INavigationService, NavigationService>();

		builder.Services.AddTransient<LoginViewModel>();
		builder.Services.AddTransient<LoginPage>();

		builder.Services.AddTransient<TabPage>();
		builder.Services.AddTransient<TabPageViewModel>();

		builder.Services.AddTransient<MainPage>();
		builder.Services.AddTransient<MainPageViewModel>();

		builder.Services.AddTransient<MainPage2>();
		builder.Services.AddTransient<MainPage2ViewModel>();


#if DEBUG
        builder.Logging.AddDebug();
#endif

		var app = builder.Build();
		return app;
	}
}
