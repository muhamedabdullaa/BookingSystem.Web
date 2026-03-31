
using Shared.TimeSlotsDto;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.ServiceDtos
{
	public class ServiceDto
	{
		public int Id { get; set; }
		[Required]
		[StringLength(20, MinimumLength = 5, ErrorMessage = "Name Of Service Must Be Between 5 and 20")]
		public string Name { get; set; }
		[Required]
		[Range(30, 60, ErrorMessage = "Duration Must Be Between 30 and 60")]
		public int DurationInMinutes { get; set; }
		[Required]
		[Range(100, 1000, ErrorMessage = "Price Must Be Between 100 and 1000")]
		public decimal Price { get; set; }
		public List<TimeSlotDto> TimeSlots { get; set; }
	}
}
