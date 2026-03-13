using Declaration.Application.DTOs.Declarations;
using Declaration.Application.DTOs.Declarations.Audit;
using Declaration.Application.DTOs.Declarations.ManualInputs;
using Declaration.Application.DTOs.Errors;
using Declaration.Application.Interfaces.Services.Tax;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Declaration.API.Controllers
{
    [ApiController]
    [Route("api/companies/{companyId:int}/declarations")]
    [Authorize(Policy = "CompanyAccess")]
    [Produces("application/json")]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
    public class TaxDeclarationsController : ControllerBase
    {
        private readonly ITaxDeclarationService _service;

        public TaxDeclarationsController(ITaxDeclarationService service)
        {
            _service = service;
        }

        /// <summary>Create declaration for company.</summary>
        [HttpPost]
        [ProducesResponseType(typeof(DeclarationSummaryResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Create([FromRoute] int companyId, [FromBody] CreateDeclarationRequest request, CancellationToken ct)
        {
            var result = await _service.CreateAsync(companyId, request, ct);
            return CreatedAtAction(nameof(GetById), new { companyId, id = result.Id }, result);
        }

        /// <summary>Get declaration by id.</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(DeclarationDetailResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById([FromRoute] int companyId, int id, CancellationToken ct)
        {
            var result = await _service.GetByIdAsync(id, ct);
            if (result is null || result.CompanyId != companyId) return NotFound();
            return Ok(result);
        }

        /// <summary>List declarations by company.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<DeclarationSummaryResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByCompany([FromRoute] int companyId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
            => Ok(await _service.GetByCompanyAsync(companyId, page, pageSize, ct));

        /// <summary>Delete draft declaration.</summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete([FromRoute] int companyId, int id, CancellationToken ct)
        {
            if (!await DeclarationBelongsToCompanyAsync(companyId, id, ct)) return NotFound();
            await _service.DeleteAsync(id, ct);
            return NoContent();
        }

        /// <summary>Update profit distribution section.</summary>
        [HttpPut("{declarationId:int}/profit-distribution")]
        [ProducesResponseType(typeof(DeclarationDetailResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateProfitDistribution([FromRoute] int companyId, int declarationId, UpdateProfitDistributionRequest request, CancellationToken ct)
        {
            var guard = await GuardAsync(companyId, declarationId, ct);
            if (guard is not null) return guard;
            return Ok(await _service.UpdateProfitDistributionAsync(declarationId, request, ct));
        }

        /// <summary>Update non-business expenses section.</summary>
        [HttpPut("{declarationId:int}/non-business-expenses")]
        [ProducesResponseType(typeof(DeclarationDetailResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateNonBusinessExpenses([FromRoute] int companyId, int declarationId, UpdateNonBusinessExpensesRequest request, CancellationToken ct)
        {
            var guard = await GuardAsync(companyId, declarationId, ct);
            if (guard is not null) return guard;
            return Ok(await _service.UpdateNonBusinessExpensesAsync(declarationId, request, ct));
        }

        /// <summary>Update payments to exempt parties section.</summary>
        [HttpPut("{declarationId:int}/payments-to-exempt-parties")]
        [ProducesResponseType(typeof(DeclarationDetailResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdatePaymentsToExemptParties([FromRoute] int companyId, int declarationId, UpdatePaymentsToExemptPartiesRequest request, CancellationToken ct)
        {
            var guard = await GuardAsync(companyId, declarationId, ct);
            if (guard is not null) return guard;
            return Ok(await _service.UpdatePaymentsToExemptPartiesAsync(declarationId, request, ct));
        }

        /// <summary>Update free supply and shortages section.</summary>
        [HttpPut("{declarationId:int}/free-supply-and-shortages")]
        [ProducesResponseType(typeof(DeclarationDetailResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateFreeSupplyAndShortages([FromRoute] int companyId, int declarationId, UpdateFreeSupplyAndShortagesRequest request, CancellationToken ct)
        {
            var guard = await GuardAsync(companyId, declarationId, ct);
            if (guard is not null) return guard;
            return Ok(await _service.UpdateFreeSupplyAndShortagesAsync(declarationId, request, ct));
        }

        /// <summary>Update excess representation expense section.</summary>
        [HttpPut("{declarationId:int}/excess-representation-expense")]
        [ProducesResponseType(typeof(DeclarationDetailResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateExcessRepresentationExpense([FromRoute] int companyId, int declarationId, UpdateExcessRepresentationExpenseRequest request, CancellationToken ct)
        {
            var guard = await GuardAsync(companyId, declarationId, ct);
            if (guard is not null) return guard;
            return Ok(await _service.UpdateExcessRepresentationExpenseAsync(declarationId, request, ct));
        }

        /// <summary>Update loan and capital ledger section.</summary>
        [HttpPut("{declarationId:int}/loan-and-capital-ledger")]
        [ProducesResponseType(typeof(DeclarationDetailResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateLoanAndCapitalLedger([FromRoute] int companyId, int declarationId, UpdateLoanAndCapitalLedgerRequest request, CancellationToken ct)
        {
            var guard = await GuardAsync(companyId, declarationId, ct);
            if (guard is not null) return guard;
            return Ok(await _service.UpdateLoanAndCapitalLedgerAsync(declarationId, request, ct));
        }

        /// <summary>Update old system tax credit section.</summary>
        [HttpPut("{declarationId:int}/old-system-tax-credit")]
        [ProducesResponseType(typeof(DeclarationDetailResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateOldSystemTaxCredit([FromRoute] int companyId, int declarationId, UpdateOldSystemTaxCreditRequest request, CancellationToken ct)
        {
            var guard = await GuardAsync(companyId, declarationId, ct);
            if (guard is not null) return guard;
            return Ok(await _service.UpdateOldSystemTaxCreditAsync(declarationId, request, ct));
        }

        /// <summary>Add old system tax credit correction row.</summary>
        [HttpPost("{declarationId:int}/old-system-tax-credit-correction")]
        [ProducesResponseType(typeof(DeclarationDetailResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> AddOldSystemTaxCreditCorrection([FromRoute] int companyId, int declarationId, AddOldSystemTaxCreditCorrectionRequest request, CancellationToken ct)
        {
            var guard = await GuardAsync(companyId, declarationId, ct);
            if (guard is not null) return guard;
            return Ok(await _service.AddOldSystemTaxCreditCorrectionAsync(declarationId, request, ct));
        }

        /// <summary>Remove old system tax credit correction row.</summary>
        [HttpDelete("{declarationId:int}/old-system-tax-credit-correction/{correctionId:int}")]
        [ProducesResponseType(typeof(DeclarationDetailResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RemoveOldSystemTaxCreditCorrection([FromRoute] int companyId, int declarationId, int correctionId, CancellationToken ct)
        {
            if (!await DeclarationBelongsToCompanyAsync(companyId, declarationId, ct)) return NotFound();
            return Ok(await _service.RemoveOldSystemTaxCreditCorrectionAsync(declarationId, correctionId, ct));
        }


        /// <summary>Update gambling tax computation section.</summary>
        [HttpPut("{declarationId:int}/gambling-tax-computation")]
        [ProducesResponseType(typeof(DeclarationDetailResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateGamblingTaxComputation([FromRoute] int companyId, int declarationId, UpdateGamblingTaxComputationRequest request, CancellationToken ct)
        {
            var guard = await GuardAsync(companyId, declarationId, ct);
            if (guard is not null) return guard;
            return Ok(await _service.UpdateGamblingTaxComputationAsync(declarationId, request, ct));
        }

        /// <summary>Prefill declaration from banking data.</summary>
        [HttpPost("{id:int}/prefill-from-bank")]
        [ProducesResponseType(typeof(DeclarationDetailResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> PrefillFromBank([FromRoute] int companyId, int id, CancellationToken ct)
        {
            if (!await DeclarationBelongsToCompanyAsync(companyId, id, ct)) return NotFound();
            return Ok(await _service.PrefillFromBankDataAsync(id, ct));
        }

        //[HttpPut("audit-based-tax-reduction")]
        //public async Task<IActionResult> UpdateAuditBasedTaxReduction(
        //    UpdateAuditBasedTaxReductionRequest request, CancellationToken ct)
        //    => Ok(await _service.UpdateAuditBasedTaxReductionAsync(request, ct));


        /// <summary>Update manual tax computation inputs.</summary>
        [HttpPut("{declarationId:int}/manual-tax-inputs")]
        [ProducesResponseType(typeof(DeclarationDetailResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateManualTaxInputs([FromRoute] int companyId, int declarationId, UpdateTaxComputationManualInputsRequest request, CancellationToken ct)
        {
            var guard = await GuardAsync(companyId, declarationId, ct);
            if (guard is not null) return guard;
            return Ok(await _service.UpdateManualTaxInputsAsync(declarationId, request, ct));
        }

        /// <summary>Calculate declaration tax computation.</summary>
        [HttpPost("{id:int}/calculate")]
        [ProducesResponseType(typeof(DeclarationDetailResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Calculate([FromRoute] int companyId, int id, CancellationToken ct)
        {
            if (!await DeclarationBelongsToCompanyAsync(companyId, id, ct)) return NotFound();
            return Ok(await _service.CalculateAsync(id, ct));
        }

        /// <summary>Submit declaration.</summary>
        [HttpPost("{id:int}/submit")]
        [ProducesResponseType(typeof(DeclarationDetailResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Submit([FromRoute] int companyId, int id, CancellationToken ct)
        {
            if (!await DeclarationBelongsToCompanyAsync(companyId, id, ct)) return NotFound();
            return Ok(await _service.SubmitAsync(id, ct));
        }

        private async Task<bool> DeclarationBelongsToCompanyAsync(int companyId, int declarationId, CancellationToken ct)
        {
            var declaration = await _service.GetByIdAsync(declarationId, ct);
            return declaration is not null && declaration.CompanyId == companyId;
        }

        private async Task<IActionResult?> GuardAsync(int companyId, int declarationId, CancellationToken ct)
        {
            if (!await DeclarationBelongsToCompanyAsync(companyId, declarationId, ct))
                return NotFound();

            return null;
        }
    }
}
