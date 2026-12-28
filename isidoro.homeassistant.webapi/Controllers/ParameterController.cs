using isidoro.homeassistant.application.Parameter.Primary_Ports;
using isidoro.homeassistant.application.Parameter.Primary_Ports.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace isidoro.homeassistant.webapi.Controllers
{
	[ApiController]
	[Route("[controller]")]
	public class ParameterController(
		IParameterService parameterService) : ControllerBase
	{
		[HttpGet]
		[ProducesResponseType(typeof(IEnumerable<GetParameterResponse>), StatusCodes.Status200OK)]
		public async Task<IActionResult> GetAllParametersAsync()
		{
			var result = await parameterService.GetAllParametersAsync();
			return Ok(result);
		}
	}
}
