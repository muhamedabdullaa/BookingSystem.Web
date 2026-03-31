using DomainLayer.Contracts;
using DomainLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer.Specifications
{
	internal class BookingSpecifications : BaseSpecification<Bookings,int>
	{
		public BookingSpecifications():base(null)
		{
			AddInclude(B=>B.Service);
			AddInclude(B=>B.User);
		}
		public BookingSpecifications(int id) : base(B=> B.Id == id)
		{
			AddInclude(B => B.Service);
			AddInclude(B => B.User);
		}
	}
}
