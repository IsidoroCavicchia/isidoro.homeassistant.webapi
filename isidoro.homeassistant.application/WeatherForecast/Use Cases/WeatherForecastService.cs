using isidoro.homeassistant.application.WeatherForecast.Primary_Ports;
using isidoro.homeassistant.application.WeatherForecast.Primary_Ports.Interfaces;
using isidoro.homeassistant.domain;

namespace isidoro.homeassistant.application.WeatherForecast.Use_Cases
{
	public class WeatherForecastService : IWeatherForecastService
	{
		private static readonly string[] Summaries =
		[
			"Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
		];

		public Task<IEnumerable<GetWeatherForecastResponse>> GetWeatherForecastAsync()
		{
			var list = Enumerable.Range(1, 5).Select(index => new domain.WeatherForecast
			{
				Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
				TemperatureC = Random.Shared.Next(-20, 55),
				Summary = Summaries[Random.Shared.Next(Summaries.Length)]
			})
			.ToArray();

			return Task.FromResult<IEnumerable<GetWeatherForecastResponse>>(list.Select(f => new GetWeatherForecastResponse
			{
				Date = f.Date,
				TemperatureC = f.TemperatureC,
				TemperatureF = f.TemperatureF,
				Summary = f.Summary
			}));
		}
	}
}
