using DomainLayer.Models.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Models
{
	public class Bookings : BaseEntity<int>
	{
		public Service Service { get; set; }
		public int ServiceId { get; set; }
		public AppUser User { get; set; }
		public string UserId { get; set; } = null!;
		public TimeSlots TimeSlots { get; set; }
		public int TimeSlotsId { get; set; }
		public Status Status { get; set; }
		public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	}
}
