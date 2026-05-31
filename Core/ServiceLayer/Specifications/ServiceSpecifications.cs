using DomainLayer.Models;
using Shared;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer.Specifications
{
	public class ServiceSpecifications : BaseSpecification<Service,int>
	{
		public ServiceSpecifications(ServiceQueryParams queryParams) : base(p => (string.IsNullOrWhiteSpace(queryParams.Search) || p.Name.ToLower().Contains(queryParams.Search.ToLower())))
		{
			AddInclude(S=>S.TimeSlots);

			switch (queryParams.SortingOptions)
			{
				case ServiceSortingOptions.NameAsc:
					AddOrderByAsc(S => S.Name);
					break;

				case ServiceSortingOptions.NameDesc:
					AddOrderByDesc(S => S.Name);
					break;

				case ServiceSortingOptions.PriceAsc:
					AddOrderByAsc(S => S.Price);
					break;
				default:
					AddOrderByDesc(S => S.Price);
					
					break;




			}
			ApplyPagination(queryParams.PageSize,queryParams.PageIndex);
			
		}
		public ServiceSpecifications(int id) : base(S => S.Id == id)
		{
			AddInclude(S => S.TimeSlots);
		}
	}

}
