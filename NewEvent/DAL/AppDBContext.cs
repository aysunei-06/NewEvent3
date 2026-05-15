using Microsoft.EntityFrameworkCore;
using NewEvent.Models;

namespace NewEvent.DAL
{
    public class AppDBContext: DbContext
	{
		public AppDBContext(DbContextOptions<AppDBContext> options) : base(options) { }
		public DbSet<Speakers> Speakers { get; set; }


	}
}
