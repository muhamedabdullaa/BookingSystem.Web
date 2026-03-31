using AutoMapper;
using DomainLayer.Contracts;
using DomainLayer.Models;
using ServiceAbstraction;
using Shared.TimeSlotsDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer
{
	public class TimeSlotsService : ITimeSlotsService
	{
		private readonly IUnitOfWork unitOfWork;
		private readonly IMapper mapper;

		public TimeSlotsService(IUnitOfWork unitOfWork , IMapper mapper)
		{
			this.unitOfWork = unitOfWork;
			this.mapper = mapper;
		}
		public async Task<TimeSlotDto> AddTimeSlotAsync(TimeSlotDto timeSlots)
		{
			var mappedTimeSlot = mapper.Map<TimeSlots>(timeSlots);
			var timeSlot =  unitOfWork.GetRepository<TimeSlots, int>().AddAsync(mappedTimeSlot);
			if (timeSlot is null) throw new Exception("Failed To Add TimeSlot");
			await unitOfWork.SaveChangesAsync();
			return timeSlots;
		}

		public async Task<bool> DeleteTimeSlotAsync(int Id)
		{
			var timeSlot = await unitOfWork.GetRepository<TimeSlots, int>().GetByIdAsync(Id);
			if (timeSlot is null) throw new Exception("There's No Time Slot Match This Id");
			unitOfWork.GetRepository<TimeSlots, int>().DeleteAsync(timeSlot);
			return await unitOfWork.SaveChangesAsync() > 0;


		}

		public async Task<IEnumerable<TimeSlots>> GetAllTimeSlotsAsync()
		{
			var timeSlots = await unitOfWork.GetRepository<TimeSlots, int>().GetAllAsync();
			if (!timeSlots.Any()) throw new Exception("There's No Time Slots");
			return timeSlots;
		}

		public async Task<TimeSlots> GetTimeSlotByIdAsync(int Id)
		{
			var timeSlot = await unitOfWork.GetRepository<TimeSlots, int>().GetByIdAsync(Id);
			if (timeSlot is null) throw new Exception("Time Slot Not Found");
			return timeSlot;
		}

		public async Task<TimeSlotDto> UpdateTimeSlotAsync(TimeSlotDto timeSlots)
		{
			var timeSlot = await unitOfWork.GetRepository<TimeSlots, int>().GetByIdAsync(timeSlots.Id);

			if (timeSlot is null) throw new Exception("Time Slot Not Found");
			var mappedTimeSlot = mapper.Map<TimeSlots>(timeSlots);
			unitOfWork.GetRepository<TimeSlots, int>().UpdateAsync(mappedTimeSlot);
			return timeSlots;

		}

	
	}
}
