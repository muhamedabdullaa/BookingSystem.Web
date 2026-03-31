using DomainLayer.Models;
using Shared.BookingDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstraction
{
	public interface IBookingService
	{
		Task<IEnumerable<BookingDto>> GetAllBookings();
		Task<BookingDto> GetBookingById(int Id);
		Task<BookingDto> CreateBooking(BookingDto booking);
		Task<BookingDto?> UpdateBooking(BookingDto booking);
		Task<BookingDto?> DeleteBooking(BookingDto booking);


	}
}
