using Declaration.Application.DTOs.Errors;
using Declaration.Application.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Declaration.API.Middlewares
{
    public sealed class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;
        private readonly IWebHostEnvironment _env;

        public GlobalExceptionMiddleware(
            RequestDelegate next,
            ILogger<GlobalExceptionMiddleware> logger,
            IWebHostEnvironment env)
        {
            _next = next;
            _logger = logger;
            _env = env;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await WriteError(context, ex);
            }
        }

        private async Task WriteError(HttpContext ctx, Exception ex)
        {
            int status;
            var response = new ApiErrorResponse { TraceId = ctx.TraceIdentifier };

            switch (ex)
            {
                //case ValidationAppException vex:
                //    status = StatusCodes.Status400BadRequest;
                //    response.Code = "validation_error";
                //    response.Message = vex.Message;
                //    response.Errors = vex.Errors;
                //    break;

                case UnauthorizedAppException uex:
                    status = StatusCodes.Status401Unauthorized;
                    response.Code = "incorrect_credentials";
                    response.Message = uex.Message;
                    break;

                case ConflictException uex:
                    status = StatusCodes.Status409Conflict;
                    response.Code = "conflict";
                    response.Message = uex.Message;
                    break;

                case NotFoundException uex:
                    status = StatusCodes.Status404NotFound;
                    response.Code = "not_found";
                    response.Message = uex.Message;
                    break;

                case InvalidOperationException uex:
                    status = StatusCodes.Status400BadRequest;
                    response.Code = "bad_request";
                    response.Message = uex.Message;
                    break;

                default:
                    status = StatusCodes.Status500InternalServerError;
                    response.Code = "internal_error";
                    response.Message = "Unexpected server error";
                    _logger.LogError(ex, "Unhandled exception. TraceId: {TraceId}", ctx.TraceIdentifier);
                    break;
            }

            ctx.Response.StatusCode = status;
            ctx.Response.ContentType = "application/json";
            await ctx.Response.WriteAsJsonAsync(response);
        }
    }
}
