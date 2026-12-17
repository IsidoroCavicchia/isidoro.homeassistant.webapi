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

			var today = data.Where(d => d.Date.Day == DateTime.Now.Day)
				.OrderByDescending(t => t.TemperatureC);

			var now = data.Where(d => d.Date.Day == DateTime.Now.Day && d.Date.Hour == DateTime.Now.Hour)
				.OrderByDescending(t => t.TemperatureC).First();

			var tomorrow = data.Where(d => d.Date.Day == DateTime.Now.AddDays(1).Day)
				.OrderByDescending(t => t.TemperatureC);

			var dayAfterTomorrow = data.Where(d => d.Date.Day == DateTime.Now.AddDays(2).Day)
				.OrderByDescending(t => t.TemperatureC);

			var coldToday = today.First();
			var hotToday = today.Last();

			var coldTomorrow = tomorrow.First();
			var hotTomorrow = tomorrow.Last();

			var coldDayAfterTomorrow = dayAfterTomorrow.First();
			var hotDayAfterTomorrow = dayAfterTomorrow.Last();


			var list = new List<domain.WeatherForecast>
			{
				now, coldToday, hotToday,
				coldTomorrow, hotTomorrow,
				coldDayAfterTomorrow, hotDayAfterTomorrow
			};

			return list.Select(x => new GetWeatherForecastResponse
			{
				Date = x.Date,
				TemperatureC = Convert.ToInt32(x.TemperatureC),
				TemperatureF = Convert.ToInt32(x.TemperatureF),
				Summary = x.Summary
			});
		}
	}
}
