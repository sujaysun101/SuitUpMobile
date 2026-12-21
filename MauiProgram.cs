using Microsoft.Extensions.Logging;
using SuitUpMobile.Services;
using SuitUpMobile.Views;

namespace SuitUpMobile;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				// Uses the platform default sans for now (the prototype's
				// Manrope is not bundled). To add it, drop Manrope-Regular.ttf
				// and Manrope-Semibold.ttf into Resources/Fonts and register:
				// fonts.AddFont("Manrope-Regular.ttf", "ManropeRegular");
				// fonts.AddFont("Manrope-Semibold.ttf", "ManropeSemibold");
			});

		builder.Services.AddSingleton<JobService>();
		builder.Services.AddSingleton<TailorSession>();

		builder.Services.AddTransient<HomePage>();
		builder.Services.AddTransient<JobDetailsPage>();
		builder.Services.AddTransient<TailorPage>();
		builder.Services.AddTransient<DonePage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
