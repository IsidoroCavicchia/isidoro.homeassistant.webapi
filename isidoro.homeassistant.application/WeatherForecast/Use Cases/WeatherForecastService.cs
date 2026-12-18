using isidoro.homeassistant.application.WeatherForecast.External_Ports;
using isidoro.homeassistant.application.WeatherForecast.Primary_Ports;
using isidoro.homeassistant.application.WeatherForecast.Primary_Ports.Interfaces;

namespace isidoro.homeassistant.application.WeatherForecast.Use_Cases
{
	public class WeatherForecastService(
		IWeatherForecastRepository weatherForecastRepository) : IWeatherForecastService
	{
		private static readonly string[] Summaries =
		[
			"Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
		];

		public async Task<IEnumerable<GetWeatherForecastResponse>> GetWeatherForecastAsync()
		{
			var data = await weatherForecastRepository.GetWeatherForecastAsync();

			// Open-Meteo returns naive GMT times by default
			var utcNow = DateTime.UtcNow;
			var forecasts = data.ToList();

			var now = forecasts
				.OrderBy(d => Math.Abs((d.Date - utcNow).Ticks))
				.First();

			var result = new List<domain.WeatherForecast> { now };

			for (var i = 0; i < 3; i++)
			{
				var day = forecasts.Where(d => d.Date.Date == utcNow.Date.AddDays(i)).ToList();
				if (day.Count == 0)
					continue;

				result.Add(day.MinBy(d => d.TemperatureC)!);
				result.Add(day.MaxBy(d => d.TemperatureC)!);
			}

			return result.Select(x => new GetWeatherForecastResponse
			{
				Date = x.Date,
				TemperatureC = Convert.ToInt32(x.TemperatureC),
				TemperatureF = Convert.ToInt32(x.TemperatureF),
				Summary = x.Summary
			});
		}
	}
}
