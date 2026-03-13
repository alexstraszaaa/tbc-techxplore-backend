using Declaration.Application.DTOs.Company;
using Declaration.Application.Exceptions;
using Declaration.Application.Interfaces.Services.Company;
using Declaration.Application.Services.Companies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Declaration.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompaniesController : ControllerBase
    {
        private readonly ICompanyService _service;

        public CompaniesController(ICompanyService service)
        {
            _service = service;
        }

        [Authorize(Policy = "CompanyAccess")]
        [HttpGet("{companyId:int}")]
        public async Task<IActionResult> GetById([FromRoute] int companyId, CancellationToken ct)
        {
            var result = await _service.GetByIdAsync(companyId, ct);
            return result is null ? NotFound() : Ok(result);
        }

        [Authorize]
        [HttpPost("seed")]
        public async Task<IActionResult> SeedFromTin([FromBody] RegisterCompanyByTinRequest request, CancellationToken ct)
        {
            var rawUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(rawUserId, out var userId))
                throw new UnauthorizedAppException("User is not authenticated.");

            var result = await _service.CreateFromTinAsync(request.Tin, userId, ct);
            return Created($"/api/companies/{result.Id}", result);
        }

    }
}
