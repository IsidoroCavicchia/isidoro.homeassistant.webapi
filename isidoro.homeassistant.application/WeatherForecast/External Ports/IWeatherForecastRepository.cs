namespace isidoro.homeassistant.application.WeatherForecast.External_Ports
{
	public interface IWeatherForecastRepository
	{
		Task<IEnumerable<domain.WeatherForecast>> GetWeatherForecastAsync();
	}
}
