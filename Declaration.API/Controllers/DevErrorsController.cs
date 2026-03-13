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

        [HttpGet("by-trace/{traceId}")]
        public async Task<IActionResult> GetByTrace(string traceId, CancellationToken ct)
        {
            // hard block outside dev
            if (!_env.IsDevelopment())
            {
                return NotFound();
            }

            var item = await _query.GetByTraceIdAsync(traceId, ct);
            return item is null ? NotFound() : Ok(item);
        }
    }
}
