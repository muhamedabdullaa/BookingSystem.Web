using DomainLayer.Models;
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
		[HttpGet]
		public async Task<ActionResult<IEnumerable<BookingDto>>> GetAll()
		{
			var bookings = await serviceManager.BookingService.GetAllBookings();
			return Ok(bookings);
		}
	}
}
