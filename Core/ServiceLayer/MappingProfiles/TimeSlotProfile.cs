using AutoMapper;
using DomainLayer.Models;
using Shared.TimeSlotsDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer.MappingProfiles
{
	public class TimeSlotProfile : Profile
	{
		public TimeSlotProfile()
		{
			CreateMap<TimeSlots,TimeSlotDto>().ReverseMap();
		}
	}
}
