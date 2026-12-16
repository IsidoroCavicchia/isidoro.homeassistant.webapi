namespace isidoro.homeassistant.application.WeatherForecast.Primary_Ports.Interfaces
{
	public interface IWeatherForecastService
	{
		Task<IEnumerable<GetWeatherForecastResponse>> GetWeatherForecastAsync();
	}
}
