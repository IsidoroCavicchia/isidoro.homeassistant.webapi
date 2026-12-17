using isidoro.homeassistant.application.WeatherForecast.Primary_Ports;
using isidoro.homeassistant.application.WeatherForecast.Primary_Ports.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace isidoro.homeassistant.webapi.Controllers
{
	[Authorize]
	[ApiController]
	[Route("[controller]")]
	public class WeatherForecastController(
		IWeatherForecastService weatherForecastService) : ControllerBase
	{

		[HttpGet(Name = "GetWeatherForecast")]
		[ProducesResponseType(typeof(IEnumerable<GetWeatherForecastResponse>), StatusCodes.Status200OK)]
		public async Task<IActionResult> Get()
		{
			var result = await weatherForecastService.GetWeatherForecastAsync();
			return Ok(result);
		}
	}
}
