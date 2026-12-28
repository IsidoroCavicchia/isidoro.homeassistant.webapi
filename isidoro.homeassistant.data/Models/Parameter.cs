using System.ComponentModel.DataAnnotations;

namespace isidoro.homeassistant.data.Models
{
	public class Parameter
	{
		[Required]
		public Guid Id { get; set; }

		[Required]
		public string Name { get; set; } = string.Empty;
	}
}
