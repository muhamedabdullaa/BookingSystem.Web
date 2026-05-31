using DomainLayer.Models.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction;
using Shared.UserDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace presentation.Controllers
{
	[Route("api/[Controller]")]
	[ApiController]
	public class AccountController : ControllerBase
	{
		private readonly UserManager<AppUser> userManager;
		private readonly SignInManager<AppUser> signInManager;
		private readonly IAuthService authService;

		public AccountController(UserManager<AppUser> userManager , SignInManager<AppUser> signInManager ,IAuthService authService)
		{
			this.userManager = userManager;
			this.signInManager = signInManager;
			this.authService = authService;
		}
		#region Register
		[HttpPost("Register")]
		public async Task<ActionResult<UserDto>> Register(RegisterDto model)
		{
			var User = new AppUser()
			{
				FullName = model.DisplayName,
				Email = model.Email,
				UserName = model.Email.Split("@")[0],
				PhoneNumber = model.PhoneNumber,

			};
			var Result = await userManager.CreateAsync(User, model.Password);
			if (!Result.Succeeded) return BadRequest();
			var ReturnedUser = new UserDto()
			{
				DisplayName = User.FullName,
				Email = User.Email,
				Token = await authService.CreateTokenAsync(User, userManager)
			};
			return Ok(ReturnedUser);

		} 
		#endregion
		#region Login
		[HttpPost("Login")]
		public async Task<ActionResult<UserDto>> Login(LoginDto model)
		{
			var User = await userManager.FindByEmailAsync(model.Email);
			if (User is null) return Unauthorized();
			var Result = await signInManager.CheckPasswordSignInAsync(User, model.Password, false);
			if (!Result.Succeeded) return BadRequest();
			return Ok(new UserDto()
			{
				DisplayName = User.FullName,
				Email = User.Email,
				Token = await authService.CreateTokenAsync(User, userManager)
			});

		}
		#endregion
		#region Get Current User
		[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
		[HttpGet]
		public async Task<ActionResult<UserDto>> GetCurrentUser()
		{
			var Email = User.FindFirstValue(ClaimTypes.Email);
			var user = await userManager.FindByEmailAsync(Email);
			var ReturnedUser = new UserDto()
			{
				Email = Email,
				DisplayName = user.FullName,
				Token = await authService.CreateTokenAsync(user, userManager)
			};
			return Ok(ReturnedUser);

		}
		#endregion

	}
}
