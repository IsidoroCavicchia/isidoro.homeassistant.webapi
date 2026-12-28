namespace isidoro.homeassistant.application.Parameter.Primary_Ports.Interfaces
{
	public interface IParameterService
	{
		Task<IEnumerable<GetParameterResponse>> GetAllParametersAsync();
	}
}
