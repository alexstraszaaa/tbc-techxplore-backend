using Declaration.Application.DTOs.Errors;
using Declaration.Application.Exceptions;
using Declaration.Application.Interfaces.Services.Logging;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Declaration.API.Middlewares
{
    public sealed class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;
        private readonly IWebHostEnvironment _env;

        private static readonly object ErrorLoggedKey = new();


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

            await PersistErrorAsync(ctx, ex, status, response);

            if (!ctx.Response.HasStarted)
            {
                ctx.Response.StatusCode = status;
                ctx.Response.ContentType = "application/json";
                await ctx.Response.WriteAsJsonAsync(response);
            }
        }

        private async Task PersistErrorAsync(HttpContext ctx, Exception ex, int status, ApiErrorResponse response)
        {
            try
            {
                if (ctx.Items.ContainsKey(ErrorLoggedKey)) return; // prevent duplicate per request
                ctx.Items[ErrorLoggedKey] = true;

                var errorLogService = ctx.RequestServices.GetService<IErrorLogService>();
                if (errorLogService is null) return;

                var userId = ctx.User?.FindFirstValue(ClaimTypes.NameIdentifier)
                    ?? ctx.User?.FindFirstValue("sub");

                await errorLogService.LogAsync(
                    new ErrorLogEntry(
                        TraceId: ctx.TraceIdentifier,
                        StatusCode: status,
                        ErrorCode: response.Code,
                        ErrorMessage: response.Message,
                        ExceptionType: ex.GetType().FullName,
                        ExceptionMessage: ex.Message,
                        StackTrace: ex.StackTrace,
                        RequestPath: ctx.Request.Path.Value,
                        HttpMethod: ctx.Request.Method,
                        QueryString: ctx.Request.QueryString.Value,
                        UserId: userId,
                        EnvironmentName: _env.EnvironmentName),
                    ctx.RequestAborted);
            }
            catch (Exception logEx)
            {
                _logger.LogError(logEx, "Failed to persist exception log. TraceId: {TraceId}", ctx.TraceIdentifier);
            }
        }
    }
}