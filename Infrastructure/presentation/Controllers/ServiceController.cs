using DomainLayer.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction;
using Shared;
using Shared.ServiceDtos;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace presentation.Controllers
{
	[ApiController]
	[Route("api/[Controller]")]
	public class ServiceController : ControllerBase
	{
		private readonly IServiceManager serviceManager;

		public ServiceController(IServiceManager serviceManager)
		{
			this.serviceManager = serviceManager;
		}
		[HttpPost("CreateService")]
		public async Task<ActionResult<ServiceDto>> Create(CreateServiceDto service)
		{
			var serviceDto = await serviceManager.Service.CreateServiceAsync(service);
			return Ok(serviceDto);
		}
		
		[HttpGet("GetAll")]
		public async Task<ActionResult<PaginateResult<ServiceDto>>> GetAll([FromQuery]ServiceQueryParams queryParams)
		{
			var services = await serviceManager.Service.GetAllServicesAsync(queryParams);
			return Ok(services);

		}
		[HttpGet("{id:int}")]
		public async Task<ActionResult<ServiceDto>> GetService(int id)
		{
			var Service = await serviceManager.Service.GetServiceAsync(id);

			return Ok(Service);

		}
		[HttpDelete("DeleteService")]
		public async Task<ActionResult<ServiceDto>> DeleteService(int id)
		{
			var Service = await serviceManager.Service.DeleteServiceAsync(id);

			return Ok(Service);

		}
		[HttpPatch("UpdateService")]
		public async Task<ActionResult<ServiceDto>> UpdateService([FromBody] ServiceDto service)
		{
			var Service = await serviceManager.Service.UpdateServiceAsync(service);

			return Ok(Service);

		}

	}
}
