using Server.Exceptions;

namespace Server.Middlewares;

public class ErrorHandlingMiddleware(RequestDelegate next)
{
	internal record struct ErrorResponse(int StatusCode, string Message);

	private readonly RequestDelegate _next = next;

	public async Task InvokeAsync(HttpContext httpContext)
	{
		try
		{
			await _next(httpContext);
		} 
		catch (Exception ex)
		{
			await HandleExceptionAsync(httpContext, ex);
		}
	}

	private static async Task HandleExceptionAsync(HttpContext httpContext, Exception ex)
	{
		(int statusCode, string message) = ex switch
		{
			ArgumentException => (StatusCodes.Status400BadRequest, ex.Message),
			ItemNotFoundException => (StatusCodes.Status404NotFound, ex.Message),
			_ => (StatusCodes.Status500InternalServerError, "Unexpected error occured.")
		};

		httpContext.Response.StatusCode = statusCode;

		ErrorResponse response = new(statusCode, message);

		await httpContext.Response.WriteAsJsonAsync(response);
	}
}