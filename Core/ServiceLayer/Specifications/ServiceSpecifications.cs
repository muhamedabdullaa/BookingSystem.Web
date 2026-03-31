using DomainLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer.Specifications
{
	public class ServiceSpecifications : BaseSpecification<Service,int>
	{
		public ServiceSpecifications() : base(null)
		{
			AddInclude(S=>S.TimeSlots);
		}
		public ServiceSpecifications(int id) : base(S=>S.Id == id)
		{
			AddInclude(S=>S.TimeSlots);
	}
}
}
