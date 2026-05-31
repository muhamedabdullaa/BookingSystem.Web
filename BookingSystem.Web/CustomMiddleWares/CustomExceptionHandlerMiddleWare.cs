using DomainLayer.Exceptions;
using Shared.ErrorModels;

namespace BookingSystem.Web.CustomMiddleWares
{
	public class CustomExceptionHandlerMiddleWare
	{
		private readonly RequestDelegate _next;
		private readonly ILogger<CustomExceptionHandlerMiddleWare> _logger;

		public CustomExceptionHandlerMiddleWare(RequestDelegate next,ILogger<CustomExceptionHandlerMiddleWare> logger)
		{
			_next = next;
			_logger = logger;
		}
		public async Task InvokeAsync(HttpContext httpContext)
		{
			try
			{
				await _next.Invoke(httpContext);
			}
			catch (Exception ex)
			{

				_logger.LogError(ex, "Something Went Wrong");

				httpContext.Response.StatusCode = ex switch
				{
					NotFoundException => StatusCodes.Status404NotFound,
					_ => StatusCodes.Status500InternalServerError
				};

				httpContext.Response.ContentType = "application/json";
				var Response = new ErrorToReturn()
				{
					StatusCode = httpContext.Response.StatusCode,
					ErrorMessage = ex.Message

				};

				await httpContext.Response.WriteAsJsonAsync(Response);
			}
		}
	}
}
