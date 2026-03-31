using AutoMapper;
using DomainLayer.Contracts;
using ServiceAbstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer
{
	public class ServiceManager(IUnitOfWork unitOfWork, IMapper mapper) : IServiceManager
	{
		

		private readonly IUnitOfWork unitOfWork;
		private readonly IMapper mapper;

		private readonly Lazy<IBookingService> _LazyBookingService = new Lazy<IBookingService>(() => new BookingService(unitOfWork, mapper));
		private readonly Lazy<IServiceService> _LazyService = new Lazy<IServiceService>(() => new ServiceService(unitOfWork, mapper));
		private readonly Lazy<ITimeSlotsService> _LazyTimeSlots = new Lazy<ITimeSlotsService>(() => new TimeSlotsService(unitOfWork ,mapper));



		public IBookingService BookingService => _LazyBookingService.Value;

		public IServiceService Service => _LazyService.Value;

		public ITimeSlotsService TimeSlotsService => _LazyTimeSlots.Value;
	
		
	}
}
