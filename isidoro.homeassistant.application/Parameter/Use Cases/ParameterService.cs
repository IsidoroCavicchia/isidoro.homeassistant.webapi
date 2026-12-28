using isidoro.homeassistant.application.Parameter.External_Ports;
using isidoro.homeassistant.application.Parameter.Primary_Ports;
using isidoro.homeassistant.application.Parameter.Primary_Ports.Interfaces;

namespace isidoro.homeassistant.application.Parameter.Use_Cases
{
	public class ParameterService(
		IParameterRepository parameterRepository) : IParameterService
	{
		public async Task<IEnumerable<GetParameterResponse>> GetAllParametersAsync()
		{
			var parameters = await parameterRepository.GetAllParametersAsync();

			return parameters.Select(p => new GetParameterResponse
			{
				Id = p.Id,
				Name = p.Name
			});
		}
	}
}
