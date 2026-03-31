using DomainLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Configurations
{
	public class ServiceConfigurations : IEntityTypeConfiguration<Service>
	{
		public void Configure(EntityTypeBuilder<Service> builder)
		{
			builder.Property(s => s.Price).HasColumnType("decimal(18,3)");
			builder.HasMany(s=>s.TimeSlots)
				.WithOne(t=>t.Service)
				.HasForeignKey(t=>t.ServiceId);
		}
		
	}
}
