using Shared.ServiceDtos;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shared.TimeSlotsDto
{
	public class TimeSlotDto
	{
		public int Id { get; set; }
		public DateTime StartTime { get; set; }
		public DateTime EndTime { get; set; }
		
		public int ServiceId { get; set; }
		public bool IsBooked { get; set; }
	}
}