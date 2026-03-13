using Declaration.Application.DTOs.Company;
using Declaration.Application.DTOs.Errors;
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
    [Produces("application/json")]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
    public class CompaniesController : ControllerBase
    {
        private readonly ICompanyService _service;

        public CompaniesController(ICompanyService service)
        {
            _service = service;
        }

        /// <summary>Get all companies.</summary>
        [Authorize(Policy = "CompanyAccess")]
        [HttpGet()]
        [ProducesResponseType(typeof(IEnumerable<CompanyResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<CompanyResponse>>> GetAll([FromRoute] int companyId, CancellationToken ct)
        {
            var result = await _service.GetAll(ct);
            return Ok(result);
        }

        /// <summary>Get a single company by id.</summary>
        [Authorize(Policy = "CompanyAccess")]
        [HttpGet("{companyId:int}")]
        [ProducesResponseType(typeof(CompanyResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById([FromRoute] int companyId, CancellationToken ct)
        {
            var result = await _service.GetByIdAsync(companyId, ct);
            return result is null ? NotFound() : Ok(result);
        }

        /// <summary>Create/register company from TIN and assign current user as owner.</summary>
        /// <remarks>
        /// Sample request:
        /// {
        ///   "tin": "204495365"
        /// }
        /// </remarks>
        [Authorize]
        [HttpPost("seed")]
        [ProducesResponseType(typeof(CompanyResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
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
