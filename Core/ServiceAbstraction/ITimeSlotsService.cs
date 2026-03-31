using DomainLayer.Models;
using Shared.TimeSlotsDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstraction
{
	public interface ITimeSlotsService
	{
		Task<IEnumerable<TimeSlots>> GetAllTimeSlotsAsync();
		Task<TimeSlotDto> AddTimeSlotAsync(TimeSlotDto timeSlots);
		Task<TimeSlots> GetTimeSlotByIdAsync(int Id);
		Task<bool> DeleteTimeSlotAsync(int Id);
		Task<TimeSlotDto> UpdateTimeSlotAsync(TimeSlotDto timeSlots);

	}
}
