using DomainLayer.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction;
using Shared.BookingDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace presentation.Controllers
{
	[ApiController]
	[Route("api/[Controller]")]//BaseUrl/api/Booking
	public class BookingController : ControllerBase
	{
		private readonly IServiceManager serviceManager;

		public BookingController(IServiceManager serviceManager)
		{
			this.serviceManager = serviceManager;
		}
		// Token  "eyJhbGciOiJodHRwOi8vd3d3LnczLm9yZy8yMDAxLzA0L3htbGRzaWctbW9yZSNobWFjLXNoYTI1NiIsInR5cCI6IkpXVCJ9.eyJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9uYW1lIjoiTW9oYW1lZCBBYmRhbGxhaCIsImh0dHA6Ly9zY2hlbWFzLnhtbHNvYXAub3JnL3dzLzIwMDUvMDUvaWRlbnRpdHkvY2xhaW1zL2VtYWlsYWRkcmVzcyI6Ik1vQEdtYWlsLmNvbSIsImV4cCI6MTc3ODUxMDk0NCwiaXNzIjoiaHR0cDovL2xvY2FsaG9zdDo1MTc0IiwiYXVkIjoiTXlTZWN1cmVBcGlVc2VycyJ9.RkrHTpeiAEFlpmC0dCGTOHRkJPd6fysisSculJOxdqg"
		[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
		[HttpGet]
		public async Task<ActionResult<IEnumerable<BookingDto>>> GetAll()
		{
			var bookings = await serviceManager.BookingService.GetAllBookings();
			return Ok(bookings);
		}
	}
}
