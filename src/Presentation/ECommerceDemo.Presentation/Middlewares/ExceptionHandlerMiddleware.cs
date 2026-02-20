using ECommerceDemo.Application.Wrappers;
using System.Net;

namespace ECommerceDemo.Presentation.Middlewares
{
    public class ExceptionHandlerMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionHandlerMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (BadHttpRequestException ex)
            {
                context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                await context.Response.WriteAsJsonAsync(new MessageResponse(StatusCodes.Status400BadRequest, "Bir hata oluştu.", ex.Message));
            }
            catch (UnauthorizedAccessException ex)
            {
                context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                await context.Response.WriteAsJsonAsync(new MessageResponse(StatusCodes.Status401Unauthorized, "Bir hata oluştu.", ex.Message));
            }
            catch (Exception ex)
            {
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                await context.Response.WriteAsJsonAsync(new MessageResponse(StatusCodes.Status500InternalServerError, "Bir hata oluştu.", ex.Message));
            }
        }
    }
}
