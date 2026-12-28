using Microsoft.EntityFrameworkCore;

namespace isidoro.homeassistant.data
{
	public class HomeAssistantContext : DbContext
	{
		public HomeAssistantContext(DbContextOptions<HomeAssistantContext> options) : base(options)
		{
		}

		public DbSet<data.Models.Parameter> Parameters { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);
		}
	}
}
