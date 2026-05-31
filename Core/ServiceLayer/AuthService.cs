using DomainLayer.Models.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ServiceAbstraction;
using System;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer
{
	public class AuthService : IAuthService
	{
		private readonly IConfiguration configuration;

		public AuthService(IConfiguration configuration)
		{
			this.configuration = configuration;
		}
		public async Task<string> CreateTokenAsync(AppUser user, UserManager<AppUser> userManager)
		{
			// Private Claims
			var AuhtClaims = new List<Claim>()
			{
				new Claim(ClaimTypes.Name,user.FullName),
				new Claim(ClaimTypes.Email , user.Email)
			};
			var userRoles = await userManager.GetRolesAsync(user);
			foreach (var role in userRoles)
			{
				AuhtClaims.Add(new Claim(ClaimTypes.Role,role));
			}
			var authKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWt:AuthKey"] ?? string.Empty));

			var Token = new JwtSecurityToken(
				audience: configuration["JWT:ValidAudience"],
				issuer : configuration["JWT:ValidIssure"],
				expires :DateTime.Now.AddDays(double.Parse(configuration["JWT:DurationInDays"] ?? "0")),
				claims : AuhtClaims ,
				signingCredentials : new SigningCredentials(authKey,SecurityAlgorithms.HmacSha256Signature)
				
				);
			return new JwtSecurityTokenHandler().WriteToken(Token);
			
			
			
		}
	}
}
