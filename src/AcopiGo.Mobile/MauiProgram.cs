using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;

namespace AcopiGo.Mobile;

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
				fonts.AddFont("Inter_400Regular.ttf", "InterRegular");
				fonts.AddFont("Inter_700Bold.ttf", "InterBold");
				fonts.AddFont("Montserrat_700Bold.ttf", "MontserratBold");
			});

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
