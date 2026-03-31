using AutoMapper;
using DomainLayer.Models;
using Shared.ServiceDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer.MappingProfiles
{
	internal class ServiceProfile : Profile
	{
		public ServiceProfile()
		{
			CreateMap<Service, ServiceDto>().ReverseMap();	
			CreateMap<Service, CreateServiceDto>().ReverseMap();
		}

	}
}
