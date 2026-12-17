using Microsoft.Extensions.DependencyInjection;

namespace isidoro.homeassistant.data.Configurations
{
	public static class Depedencies
	{
		public static IServiceCollection AddData(this IServiceCollection services)
		{
			services.AddScoped<application.WeatherForecast.External_Ports.IWeatherForecastRepository, WeatherForecast.WeatherForecastRepository>();
			return services;
		}
	}
}
