using Microsoft.Extensions.DependencyInjection;

namespace isidoro.homeassistant.application.Configuration
{
	public static class Depedencies
	{
		public static IServiceCollection AddApplication(this IServiceCollection services)
		{
			services.AddScoped<WeatherForecast.Primary_Ports.Interfaces.IWeatherForecastService, WeatherForecast.Use_Cases.WeatherForecastService>();
			return services;
		}
	}
}
