using Shared.TimeSlotsDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.BookingDtos
{
	public class BookingDto
	{
		public int Id { get; set; }
		public string ServiceName { get; set; }

		public string User { get; set; }

		public List<TimeSlotDto> TimeSlots { get; set; }

		public StatusDto Status { get; set; }
		public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	}
}
