using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Models
{
	public class TimeSlots : BaseEntity<int>
	{
		public DateTime StartTime { get; set; }
		public DateTime EndTime { get; set; }
		public Service Service { get; set; }
		public int ServiceId { get; set; }
		public bool IsBooked { get; set; }
	}
}
