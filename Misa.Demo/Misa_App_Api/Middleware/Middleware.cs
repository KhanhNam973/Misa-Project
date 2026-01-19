using Microsoft.AspNetCore.Http;
using Misa.Core.Exception;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;

namespace Misa.Api.Middleware
{
    public class ValidateExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ValidateExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (ValidateException ex)
            {
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;

                var response = new
                {
                    Message = "Validation Failed",
                    Errors = ex.Errors
                };

                var json = JsonSerializer.Serialize(response);
                await context.Response.WriteAsync(json);
            }
        }
    }
}
