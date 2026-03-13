using Declaration.Application.DTOs.Errors;
using Declaration.Application.Interfaces.Services.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Declaration.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "InternalDebug")]
    [ApiExplorerSettings(IgnoreApi = false)]
    public class DevErrorsController : ControllerBase
    {
        private readonly IWebHostEnvironment _env;
        private readonly IErrorLogQueryService _query;

        public DevErrorsController(IWebHostEnvironment env, IErrorLogQueryService query)
        {
            _env = env;
            _query = query;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] ErrorLogFilter filter, CancellationToken ct)
        {
            if (!_env.IsDevelopment()) return NotFound();
            return Ok(await _query.SearchAsync(filter, ct));
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(long id, CancellationToken ct)
        {
            if (!_env.IsDevelopment()) return NotFound();
            var item = await _query.GetByIdAsync(id, ct);
            return item is null ? NotFound() : Ok(item);
        }
    }
}
