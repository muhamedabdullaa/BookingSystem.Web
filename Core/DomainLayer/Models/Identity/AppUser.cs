
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Models.Identity
{
	public class AppUser : IdentityUser
	{
		
		public string FullName { get; set; } = null!;
		public DateOnly DateOfBirth { get; set; }
	}
}
