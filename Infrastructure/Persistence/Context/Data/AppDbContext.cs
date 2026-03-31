using DomainLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Context.Data
{
	public class AppDbContext : DbContext
	{
		public DbSet<Service> Services { get; set; }
		public DbSet<TimeSlots> TimeSlots { get; set; }
		public DbSet<Bookings> Bookings { get; set; }

		public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
		{
			
		}
		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.ApplyConfigurationsFromAssembly(typeof(AssemblyRefrence).Assembly);
		}
	}
}
