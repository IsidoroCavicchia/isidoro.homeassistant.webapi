namespace isidoro.homeassistant.data.Mapper
{
	public static class ParameterMapper
	{
		public static domain.Parameter ToDomain(this Models.Parameter model)
		{
			return new domain.Parameter
			{
				Id = model.Id,
				Name = model.Name
			};
		}

		public static IEnumerable<domain.Parameter> ToDomain(this IEnumerable<Models.Parameter> listModel)
			=> listModel.Select(model => model.ToDomain());
	}
}
