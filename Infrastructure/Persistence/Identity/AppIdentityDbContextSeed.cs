using DomainLayer.Models.Identity;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Identity
{
	public static class AppIdentityDbContextSeed
	{
	
		public static async Task SeedUserAsync(UserManager<AppUser> userManager)
		{
			if(!userManager.Users.Any())
			{
				var User = new AppUser()
				{
					FullName = "Mohamed Abdallah",
					Email = "Mo@Gmail.com",
					UserName = "Mohamed2002",
					PhoneNumber = "01000812748"

				};
				await userManager.CreateAsync(User,"P@ssw0rd");
			}
		}
	}
}
