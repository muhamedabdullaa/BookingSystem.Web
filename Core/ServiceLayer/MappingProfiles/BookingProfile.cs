using AutoMapper;
using DomainLayer.Models;
using Shared.BookingDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer.MappingProfiles
{
	internal class BookingProfile : Profile
	{
		public BookingProfile()
		{
			CreateMap<Bookings, BookingDto>()
				.ForMember(options => options.ServiceName, options => options.MapFrom(x=>x.Service.Name))
				.ForMember(options => options.User, options => options.MapFrom(X=>X.User.FullName))
				.ForMember(options => options.TimeSlots, options => options.MapFrom(X => X.TimeSlots))
			;	
		}
	}
}
