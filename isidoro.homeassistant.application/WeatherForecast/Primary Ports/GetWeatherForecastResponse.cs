namespace isidoro.homeassistant.application.WeatherForecast.Primary_Ports
{
	public class GetWeatherForecastResponse
	{
		public DateTime Date { get; set; }

		public int TemperatureC { get; set; }

		public int TemperatureF { get; set; }

		public string? Summary { get; set; }
	}
}
