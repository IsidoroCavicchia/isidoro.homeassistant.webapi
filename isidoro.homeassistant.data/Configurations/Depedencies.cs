using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace isidoro.homeassistant.data.Configurations
{
	public static class Depedencies
	{
		public static IServiceCollection AddData(this IServiceCollection services, IConfiguration configuration)
		{
			services.AddScoped<application.Parameter.External_Ports.IParameterRepository, Repository.ParameterRepository>();
			services.AddScoped<application.WeatherForecast.External_Ports.IWeatherForecastRepository, WeatherForecast.WeatherForecastRepository>();

			services.AddDbContextPool<HomeAssistantContext>(options =>
			{
				options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"));
			});

			return services;
		}
	}
}
