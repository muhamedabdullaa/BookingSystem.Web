using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstraction
{
	public interface IServiceManager
	{
		public IBookingService BookingService { get;  }
		public IServiceService Service { get; }
		public ITimeSlotsService TimeSlotsService { get; }
	}
}
