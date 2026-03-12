using Declaration.Application.DTOs.Errors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;

namespace Declaration.API.Middlewares
{
    public sealed class JsonAuthorizationMiddlewareResultHandler : IAuthorizationMiddlewareResultHandler
    {
        private readonly AuthorizationMiddlewareResultHandler _defaultHandler = new();

        public async Task HandleAsync(
            RequestDelegate next,
            HttpContext context,
            AuthorizationPolicy policy,
            PolicyAuthorizationResult authorizeResult)
        {
            if (authorizeResult.Challenged)
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsJsonAsync(new ApiErrorResponse
                {
                    Code = "unauthorized",
                    Message = "Authentication is required.",
                    TraceId = context.TraceIdentifier
                });
                return;
            }

            if (authorizeResult.Forbidden)
            {
                var reason = authorizeResult.AuthorizationFailure?.FailureReasons.FirstOrDefault()?.Message
                             ?? "You do not have access to this company.";

                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsJsonAsync(new ApiErrorResponse
                {
                    Code = "forbidden",
                    Message = reason,
                    TraceId = context.TraceIdentifier
                });
                return;
            }

            await _defaultHandler.HandleAsync(next, context, policy, authorizeResult);
        }
    }
}
