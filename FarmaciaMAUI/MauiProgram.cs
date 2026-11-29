using FarmaciaMAUI.Pages;
using FarmaciaMAUI.Pages.Categorias;
using FarmaciaMAUI.Services;
using FarmaciaMAUI.ViewModels;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;

namespace FarmaciaMAUI;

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
		
		builder.Services.AddHttpClient<
			ICategoriaServicio,
			CategoriaServicio>(client =>
		{
			client.BaseAddress = new Uri("http://localhost:5022/api/");
		});
		
		// categorias
		builder.Services.AddTransient<CategoriaViewModel>();
		builder.Services.AddTransient<ListaCategoriasPage>();
		builder.Services.AddTransient<ConsultarCategoria>();
		// 
		return builder.Build();
	}
}
