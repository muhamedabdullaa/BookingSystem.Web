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
	internal class BookingConfigurations : IEntityTypeConfiguration<Bookings>
	{
		public void Configure(EntityTypeBuilder<Bookings> builder)
		{
			builder.HasOne(B => B.TimeSlots)
				.WithMany()
				.HasForeignKey(B => B.TimeSlotsId)
				.OnDelete(DeleteBehavior.ClientSetNull);
		}
	}
}
