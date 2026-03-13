using Declaration.Application.Interfaces.Services.Company;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Declaration.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "CompanyAccess")]
    public class CompaniesController : ControllerBase
    {
        private readonly ICompanyService _service;

        public CompaniesController(ICompanyService service)
        {
            _service = service;
        }

        [HttpGet("{companyId:int}")]
        public async Task<IActionResult> GetById([FromRoute] int companyId, CancellationToken ct)
        {
            var result = await _service.GetByIdAsync(companyId, ct);
            return result is null ? NotFound() : Ok(result);
        }
    }
}
