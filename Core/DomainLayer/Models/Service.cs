using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Models
{
	public class Service : BaseEntity<int>
	{
		public string Name { get; set; }
		public int DurationInMinutes { get; set; }
		public decimal Price { get; set; }
		public List<TimeSlots> TimeSlots { get; set; } = [];
	}
}
