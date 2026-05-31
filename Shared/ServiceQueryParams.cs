using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
	public class ServiceQueryParams
	{
		private const int DefaultPageSize = 5;
		private const int  MaxPageSize = 10;

		public ServiceSortingOptions SortingOptions { get; set; }
		public string? Search { get; set; }
		public int PageIndex { get; set; } = 1;
		private int pageSize = DefaultPageSize;

		public int PageSize
		{
			get { return pageSize; }
			set { pageSize = value > MaxPageSize ? MaxPageSize : value ; }
		}

	}
}
