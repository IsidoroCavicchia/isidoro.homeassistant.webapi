using isidoro.homeassistant.application.WeatherForecast.External_Ports;
using Newtonsoft.Json;

namespace isidoro.homeassistant.data.WeatherForecast
{
	public class WeatherForecastRepository : IWeatherForecastRepository
	{
		private readonly HttpClient _httpClient = new HttpClient();

		public async Task<IEnumerable<domain.WeatherForecast>> GetWeatherForecastAsync()
		{
			var json = await _httpClient.GetStringAsync("https://api.open-meteo.com/v1/forecast?latitude=50.4482&longitude=3.8189&hourly=temperature_2m&forecast_days=3");
			var root = JsonConvert.DeserializeObject<data.WeatherForecast.Root>(json);
			
			var weatherForecasts = new List<domain.WeatherForecast>();

			if (root?.Hourly is null || root.Hourly.Time is null || root.Hourly.Temperature2m is null)
				return null!;

			foreach(var (time, temperature) in root.Hourly.Time.Zip(root.Hourly.Temperature2m, (t, temp) => (t, temp)))
			{
				weatherForecasts.Add(new domain.WeatherForecast
				{
					Date = time,
					TemperatureC = temperature,
					Summary = "N/A"
				});
			}

			return weatherForecasts;
		}
	}
}
