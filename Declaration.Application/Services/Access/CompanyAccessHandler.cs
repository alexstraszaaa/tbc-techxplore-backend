using Declaration.Application.Interfaces.Services.Company;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Declaration.Application.Services.Access
{
    public sealed class CompanyAccessHandler : AuthorizationHandler<CompanyAccessRequirement>
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ICompanyAccessService _companyAccessService;

        public CompanyAccessHandler(
            IHttpContextAccessor httpContextAccessor,
            ICompanyAccessService companyAccessService)
        {
            _httpContextAccessor = httpContextAccessor;
            _companyAccessService = companyAccessService;
        }

        protected override async Task HandleRequirementAsync(
    AuthorizationHandlerContext context,
    CompanyAccessRequirement requirement)
        {
            var http = _httpContextAccessor.HttpContext;
            if (http is null) return;

            var userIdRaw = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userIdRaw, out var userId))
            {
                context.Fail(new AuthorizationFailureReason(this, "User id claim is missing or invalid."));
                return;
            }

            var companyIdRaw = http.Request.RouteValues["companyId"]?.ToString();
            if (!int.TryParse(companyIdRaw, out var companyId))
            {
                context.Fail(new AuthorizationFailureReason(this, "Company id is missing in route."));
                return;
            }

            var allowed = await _companyAccessService
                .CanAccessCompanyAsync(userId, companyId, http.RequestAborted);

            if (!allowed)
            {
                context.Fail(new AuthorizationFailureReason(this, "No active membership for this company."));
                return;
            }

            context.Succeed(requirement);
        }

    }
}
