using Infrastructure;
using Shared;

namespace API.Middlewares
{
    //public sealed class ErrorHandlingMiddleware
    //{
    //    private readonly RequestDelegate _next;
    //    // private readonly ILogger<ErrorHandlingMiddleware> _logger;

    //    public ErrorHandlingMiddleware(RequestDelegate next/*, ILogger<ErrorHandlingMiddleware> logger*/)
    //    {
    //        _next = next;
    //        //   _logger = logger;
    //    }

    //    public async Task InvokeAsync(HttpContext context)
    //    {
    //        try
    //        {
    //            await _next(context);
    //        }
    //        catch (AppException ex) // Exceptions مخصصة مثل CurrentUser
    //        {
    //            // _logger.LogWarning(ex, "Authorization or domain error");

    //            context.Response.StatusCode = StatusCodes.Status403Forbidden;
    //            context.Response.ContentType = "application/json";

    //            await context.Response.WriteAsJsonAsync(new
    //            {
    //                success = false,
    //                data = (object)null,
    //                error = new
    //                {
    //                    code = "Unauthorized",
    //                    message = "You are not authorized to access this resource"
    //                }
    //            });
    //        }
    //        catch (Exception ex)
    //        {
    //            // _logger.LogError(ex, "Unexpected error");

    //            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
    //            context.Response.ContentType = "application/json";

    //            await context.Response.WriteAsJsonAsync(new
    //            {
    //                success = false,
    //                data = (object)null,
    //                error = new
    //                {
    //                    code = "InternalError",
    //                    message = "An unexpected error occurred"
    //                }
    //            });
    //        }
    //    }
    //}
}