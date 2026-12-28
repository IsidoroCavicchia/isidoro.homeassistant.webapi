using Microsoft.Extensions.DependencyInjection;

namespace isidoro.homeassistant.application.Configuration
{
	public static class Depedencies
	{
		public static IServiceCollection AddApplication(this IServiceCollection services)
		{
			services.AddScoped<Parameter.Primary_Ports.Interfaces.IParameterService, Parameter.Use_Cases.ParameterService>();
			services.AddScoped<WeatherForecast.Primary_Ports.Interfaces.IWeatherForecastService, WeatherForecast.Use_Cases.WeatherForecastService>();
			return services;
		}
	}
}
