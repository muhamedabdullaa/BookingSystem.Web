using AutoMapper;
using DomainLayer.Contracts;
using DomainLayer.Models;
using ServiceAbstraction;
using ServiceLayer.Specifications;
using Shared.BookingDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer
{
	public class BookingService : IBookingService
	{
		private readonly IUnitOfWork unitOfWork;
		private readonly IMapper mapper;

		public BookingService(IUnitOfWork unitOfWork , IMapper mapper)
		{
			this.unitOfWork = unitOfWork;
			this.mapper = mapper;
		}
		public async Task<BookingDto> CreateBooking(BookingDto booking)
		{
			var mappedBooking = mapper.Map<Bookings>(booking);
			if (mappedBooking is null) throw new Exception("Something Went Wrong , Try Again");
			 await unitOfWork.GetRepository<Bookings,int>().AddAsync(mappedBooking);
			
			return booking;

		}

		public async Task<BookingDto?> DeleteBooking(BookingDto booking)
		{
			var Booking = await unitOfWork.GetRepository<Bookings, int>().GetByIdAsync(booking.Id);
			if (Booking is null) throw new Exception("Booking Is Not Found");
			var mappedBooking = mapper.Map<Bookings>(booking);
			 unitOfWork.GetRepository<Bookings, int>().DeleteAsync(mappedBooking);

			return booking;

		}

		public async Task<IEnumerable<BookingDto>> GetAllBookings()
		{
			var spec = new BookingSpecifications();
			var Bookings = await unitOfWork.GetRepository<Bookings, int>().GetAllAsync(spec);

			var mappedBookings = mapper.Map<IEnumerable<BookingDto>>(Bookings);
			if (!mappedBookings.Any()) throw new Exception("No Bookings Available");
			return mappedBookings;
		}

		public async Task<BookingDto> GetBookingById(int Id)
		{
			var spec = new BookingSpecifications(Id);
			var booking = await unitOfWork.GetRepository<Bookings, int>().GetByIdAsync(spec);
			if (booking is null) throw new Exception("Booking Not Found");
			var MappedBooking = mapper.Map<BookingDto>(booking);
			return MappedBooking;
		}

		public async Task<BookingDto?> UpdateBooking(BookingDto booking)
		{
			var book = await unitOfWork.GetRepository<Bookings, int>().GetByIdAsync(booking.Id);
			if(book is null) throw new Exception("Booking Not Found");
			var mappedBooking = mapper.Map<Bookings>(booking);
			 unitOfWork.GetRepository<Bookings, int>().UpdateAsync(mappedBooking);
			return booking;

		}
	}
}
