using Microsoft.Extensions.Logging;
using MudBlazor.Services;
using FunSail.Client.Shared.Services;
using FunSail.Client.Mobile.Services;

namespace FunSail.Client.Mobile;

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
			});

		builder.Services.AddMauiBlazorWebView();
		builder.Services.AddMudServices();

		// Register App State & Services
		builder.Services.AddSingleton<ILocalStorageService, MauiPreferencesStorageService>();
		builder.Services.AddSingleton<UserStateStore>();
		builder.Services.AddSingleton<IAuthService, AuthService>();
		builder.Services.AddSingleton<LocalizationService>();
		builder.Services.AddSingleton<MarinaService>();
		builder.Services.AddSingleton<GalleyService>();
		builder.Services.AddSingleton<MarineWeatherService>();
		builder.Services.AddScoped<SoundFxService>();

#if DEBUG
		builder.Services.AddBlazorWebViewDeveloperTools();
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
