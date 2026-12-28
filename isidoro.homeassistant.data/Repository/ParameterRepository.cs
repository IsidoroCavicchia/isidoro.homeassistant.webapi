using isidoro.homeassistant.application.Parameter.External_Ports;
using isidoro.homeassistant.data.Mapper;
using isidoro.homeassistant.domain;
using Microsoft.EntityFrameworkCore;

namespace isidoro.homeassistant.data.Repository
{
	public class ParameterRepository(
		HomeAssistantContext context) : IParameterRepository
	{
		public async Task<IEnumerable<Parameter>> GetAllParametersAsync()
		{
			var data = await context.Parameters.ToListAsync();
			return data.ToDomain();
		}
	}
}
