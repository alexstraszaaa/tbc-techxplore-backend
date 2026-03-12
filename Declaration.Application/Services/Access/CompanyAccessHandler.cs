using Declaration.Application.Interfaces.Services;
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
            if (!Guid.TryParse(userIdRaw, out var userId)) return;

            var companyIdRaw = http.Request.RouteValues["companyId"]?.ToString();
            if (!int.TryParse(companyIdRaw, out var companyId)) return;

            var allowed = await _companyAccessService
                .CanAccessCompanyAsync(userId, companyId, http.RequestAborted);

            if (allowed) context.Succeed(requirement);
        }
    }
}
