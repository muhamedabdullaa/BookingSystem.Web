using DomainLayer.Contracts;
using DomainLayer.Models;
using Shared;
using Shared.ServiceDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstraction
{
	public interface IServiceService
	{
		Task<CreateServiceDto> CreateServiceAsync(CreateServiceDto serviceDto);
		Task<ServiceDto?> UpdateServiceAsync(ServiceDto serviceDto);
		Task<ServiceDto?> DeleteServiceAsync(int id);
		Task<ServiceDto?> GetServiceAsync(int serviceId);
		Task<PaginateResult<ServiceDto>> GetAllServicesAsync(ServiceQueryParams queryParams );
		
	}
}
