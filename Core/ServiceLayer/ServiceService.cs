using AutoMapper;
using DomainLayer.Contracts;
using DomainLayer.Exceptions;
using DomainLayer.Models;
using ServiceAbstraction;
using ServiceLayer.Specifications;
using Shared;
using Shared.ServiceDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer
{
	public class ServiceService : IServiceService
	{
		private readonly IUnitOfWork unitOfWork;
		private readonly IMapper mapper;

		public ServiceService(IUnitOfWork unitOfWork , IMapper mapper)
		{
			this.unitOfWork = unitOfWork;
			this.mapper = mapper;
		}
		public  async Task<CreateServiceDto> CreateServiceAsync(CreateServiceDto serviceDto)
		{
				var mappedService = mapper.Map<Service>(serviceDto);
				if (mappedService is null) throw new Exception("Failed To Create Service");

				var CreatedService =  unitOfWork.GetRepository<Service, int>().AddAsync(mappedService);

				await unitOfWork.SaveChangesAsync();
			
			return serviceDto;
		}

		public async Task<ServiceDto?> DeleteServiceAsync(int id)
		{
			
				var GetToDelete = await unitOfWork.GetRepository<Service, int>().GetByIdAsync(id);
				if (GetToDelete is null) return null!;

				var mappedService = mapper.Map<ServiceDto>(GetToDelete);
				
				
				
				 unitOfWork.GetRepository<Service, int>().DeleteAsync(GetToDelete);

				await unitOfWork.SaveChangesAsync();

			return mappedService;
		}

		public async Task<PaginateResult<ServiceDto>> GetAllServicesAsync(ServiceQueryParams queryParams)
		{
			var spec = new ServiceSpecifications(queryParams);
			var services = await unitOfWork.GetRepository<Service, int>().GetAllAsync(spec);
			var serviceCount = services.Count();
			if (services is null || !services.Any()) return null!;
			var mappedServices = mapper.Map<IEnumerable<ServiceDto>>(services);
			
			return new PaginateResult<ServiceDto>(queryParams.PageIndex,queryParams.PageSize,serviceCount,mappedServices);
		}

		public async Task<ServiceDto?> GetServiceAsync(int serviceId)
		{
			var spec = new ServiceSpecifications(serviceId);
			var service = await unitOfWork.GetRepository<Service, int>().GetByIdAsync(spec);
			if (service is null)  throw new ServiceNotFoundException(serviceId);
			var mappedService = mapper.Map<ServiceDto>(service);
		
			return mappedService;
		}

		public async Task<ServiceDto?> UpdateServiceAsync(ServiceDto serviceDto)
		{
			var service = await unitOfWork.GetRepository<Service, int>().GetByIdAsync(serviceDto.Id);
			if (service is null) throw new Exception("Service Is Not Found");
			var mappedServices = mapper.Map<Service>(serviceDto);
			unitOfWork.GetRepository<Service,int>().UpdateAsync(mappedServices);
			await unitOfWork.SaveChangesAsync();

			return serviceDto ;
		}
	}
}
