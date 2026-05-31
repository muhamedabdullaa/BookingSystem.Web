using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction;
using Shared.TimeSlotsDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace presentation.Controllers
{
	[ApiController]
	[Route("api/[Controller]")]
	public class TimeSlotsController : ControllerBase
	{
		private readonly IServiceManager serviceManager;

		public TimeSlotsController(IServiceManager serviceManager)
		{
			this.serviceManager = serviceManager;
		}
		[HttpPost("CreateTimeSlot")]
		public async Task<ActionResult<TimeSlotDto>> Create(TimeSlotDto timeSlotDto)
		{
			var timeSlot = await serviceManager.TimeSlotsService.AddTimeSlotAsync(timeSlotDto);
			return Ok(timeSlot);
		}
		[HttpGet("GetAllService")]
		public async Task<ActionResult<IEnumerable<TimeSlotDto>>> GetAll()
		{
			var timeSlots = await serviceManager.TimeSlotsService.GetAllTimeSlotsAsync();
			return Ok(timeSlots);
		}
		[HttpGet("{id:int}")]
		public async Task<ActionResult<TimeSlotDto>> GetService(int id)
		{
			var timeSlot = await serviceManager.TimeSlotsService.GetTimeSlotByIdAsync(id);
			return Ok(timeSlot);
		}
		[HttpDelete("Delete")]
		public async Task<ActionResult<TimeSlotDto>> DeleteService(int id)
		{
			var timeSlot = await serviceManager.TimeSlotsService.GetTimeSlotByIdAsync(id);
			return Ok(timeSlot);
		}
		[HttpPatch("Update")]
		public async Task<ActionResult<TimeSlotDto>> UpdateService(TimeSlotDto timeSlotDto)
		{
			var timeSlot = await serviceManager.TimeSlotsService.UpdateTimeSlotAsync(timeSlotDto);
			return Ok(timeSlot);
		}


	}
}
