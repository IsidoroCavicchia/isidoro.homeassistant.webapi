namespace isidoro.homeassistant.application.Parameter.External_Ports
{
	public interface IParameterRepository
	{
		Task<IEnumerable<domain.Parameter>> GetAllParametersAsync();
	}
}
