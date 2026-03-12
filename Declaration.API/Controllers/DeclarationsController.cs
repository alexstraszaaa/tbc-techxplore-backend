using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Declaration.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "CompanyAccess")]
    public class DeclarationsController : ControllerBase
    {
        [HttpGet("{year:int}/{month:int}")]
        public IActionResult Get(int companyId, int year, int month)
        {
            return Ok(new { companyId, year, month });
        }
    }
}
