using Declaration.Application.DTOs.Declarations;
using Declaration.Application.DTOs.Declarations.Audit;
using Declaration.Application.DTOs.Declarations.ManualInputs;
using Declaration.Application.Interfaces.Services.Tax;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Declaration.API.Controllers
{
    [ApiController]
    [Route("api/companies/{companyId:int}/declarations")]
    [Authorize(Policy = "CompanyAccess")]
    public class TaxDeclarationsController : ControllerBase
    {
        private readonly ITaxDeclarationService _service;

        public TaxDeclarationsController(ITaxDeclarationService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromRoute] int companyId, [FromBody] CreateDeclarationRequest request, CancellationToken ct)
        {
            var result = await _service.CreateAsync(companyId, request, ct);
            return CreatedAtAction(nameof(GetById), new { companyId, id = result.Id }, result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById([FromRoute] int companyId, int id, CancellationToken ct)
        {
            var result = await _service.GetByIdAsync(id, ct);
            if (result is null || result.CompanyId != companyId) return NotFound();
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetByCompany([FromRoute] int companyId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
            => Ok(await _service.GetByCompanyAsync(companyId, page, pageSize, ct));

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int companyId, int id, CancellationToken ct)
        {
            if (!await DeclarationBelongsToCompanyAsync(companyId, id, ct)) return NotFound();
            await _service.DeleteAsync(id, ct);
            return NoContent();
        }

        [HttpPut("{declarationId:int}/profit-distribution")]
        public async Task<IActionResult> UpdateProfitDistribution([FromRoute] int companyId, int declarationId, UpdateProfitDistributionRequest request, CancellationToken ct)
        {
            var guard = await GuardAsync(companyId, declarationId, request.DeclarationId, ct);
            if (guard is not null) return guard;
            return Ok(await _service.UpdateProfitDistributionAsync(request, ct));
        }

        [HttpPut("{declarationId:int}/non-business-expenses")]
        public async Task<IActionResult> UpdateNonBusinessExpenses([FromRoute] int companyId, int declarationId, UpdateNonBusinessExpensesRequest request, CancellationToken ct)
        {
            var guard = await GuardAsync(companyId, declarationId, request.DeclarationId, ct);
            if (guard is not null) return guard;
            return Ok(await _service.UpdateNonBusinessExpensesAsync(request, ct));
        }

        [HttpPut("{declarationId:int}/payments-to-exempt-parties")]
        public async Task<IActionResult> UpdatePaymentsToExemptParties([FromRoute] int companyId, int declarationId, UpdatePaymentsToExemptPartiesRequest request, CancellationToken ct)
        {
            var guard = await GuardAsync(companyId, declarationId, request.DeclarationId, ct);
            if (guard is not null) return guard;
            return Ok(await _service.UpdatePaymentsToExemptPartiesAsync(request, ct));
        }

        [HttpPut("{declarationId:int}/free-supply-and-shortages")]
        public async Task<IActionResult> UpdateFreeSupplyAndShortages([FromRoute] int companyId, int declarationId, UpdateFreeSupplyAndShortagesRequest request, CancellationToken ct)
        {
            var guard = await GuardAsync(companyId, declarationId, request.DeclarationId, ct);
            if (guard is not null) return guard;
            return Ok(await _service.UpdateFreeSupplyAndShortagesAsync(request, ct));
        }

        [HttpPut("{declarationId:int}/excess-representation-expense")]
        public async Task<IActionResult> UpdateExcessRepresentationExpense([FromRoute] int companyId, int declarationId, UpdateExcessRepresentationExpenseRequest request, CancellationToken ct)
        {
            var guard = await GuardAsync(companyId, declarationId, request.DeclarationId, ct);
            if (guard is not null) return guard;
            return Ok(await _service.UpdateExcessRepresentationExpenseAsync(request, ct));
        }

        [HttpPut("{declarationId:int}/loan-and-capital-ledger")]
        public async Task<IActionResult> UpdateLoanAndCapitalLedger([FromRoute] int companyId, int declarationId, UpdateLoanAndCapitalLedgerRequest request, CancellationToken ct)
        {
            var guard = await GuardAsync(companyId, declarationId, request.DeclarationId, ct);
            if (guard is not null) return guard;
            return Ok(await _service.UpdateLoanAndCapitalLedgerAsync(request, ct));
        }

        [HttpPut("{declarationId:int}/old-system-tax-credit")]
        public async Task<IActionResult> UpdateOldSystemTaxCredit([FromRoute] int companyId, int declarationId, UpdateOldSystemTaxCreditRequest request, CancellationToken ct)
        {
            var guard = await GuardAsync(companyId, declarationId, request.DeclarationId, ct);
            if (guard is not null) return guard;
            return Ok(await _service.UpdateOldSystemTaxCreditAsync(request, ct));
        }

        [HttpPost("{declarationId:int}/old-system-tax-credit-correction")]
        public async Task<IActionResult> AddOldSystemTaxCreditCorrection([FromRoute] int companyId, int declarationId, AddOldSystemTaxCreditCorrectionRequest request, CancellationToken ct)
        {
            var guard = await GuardAsync(companyId, declarationId, request.DeclarationId, ct);
            if (guard is not null) return guard;
            return Ok(await _service.AddOldSystemTaxCreditCorrectionAsync(request, ct));
        }

        [HttpDelete("{declarationId:int}/old-system-tax-credit-correction/{correctionId:int}")]
        public async Task<IActionResult> RemoveOldSystemTaxCreditCorrection([FromRoute] int companyId, int declarationId, int correctionId, CancellationToken ct)
        {
            if (!await DeclarationBelongsToCompanyAsync(companyId, declarationId, ct)) return NotFound();
            return Ok(await _service.RemoveOldSystemTaxCreditCorrectionAsync(declarationId, correctionId, ct));
        }

        [HttpPut("{declarationId:int}/gambling-tax-computation")]
        public async Task<IActionResult> UpdateGamblingTaxComputation([FromRoute] int companyId, int declarationId, UpdateGamblingTaxComputationRequest request, CancellationToken ct)
        {
            var guard = await GuardAsync(companyId, declarationId, request.DeclarationId, ct);
            if (guard is not null) return guard;
            return Ok(await _service.UpdateGamblingTaxComputationAsync(request, ct));
        }

        [HttpPost("{id}/prefill-from-bank")]
        public async Task<IActionResult> PrefillFromBank(int id, CancellationToken ct)
        { 
            return Ok(await _service.PrefillFromBankDataAsync(id, ct));
        }

        //[HttpPut("audit-based-tax-reduction")]
        //public async Task<IActionResult> UpdateAuditBasedTaxReduction(
        //    UpdateAuditBasedTaxReductionRequest request, CancellationToken ct)
        //    => Ok(await _service.UpdateAuditBasedTaxReductionAsync(request, ct));

        [HttpPut("{declarationId:int}/manual-tax-inputs")]
        public async Task<IActionResult> UpdateManualTaxInputs([FromRoute] int companyId, int declarationId, UpdateTaxComputationManualInputsRequest request, CancellationToken ct)
        {
            var guard = await GuardAsync(companyId, declarationId, request.DeclarationId, ct);
            if (guard is not null) return guard;
            return Ok(await _service.UpdateManualTaxInputsAsync(request, ct));
        }

        [HttpPost("{id:int}/calculate")]
        public async Task<IActionResult> Calculate([FromRoute] int companyId, int id, CancellationToken ct)
        {
            if (!await DeclarationBelongsToCompanyAsync(companyId, id, ct)) return NotFound();
            return Ok(await _service.CalculateAsync(id, ct));
        }

        [HttpPost("{id:int}/submit")]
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

        private async Task<IActionResult?> GuardAsync(int companyId, int declarationId, int bodyDeclarationId, CancellationToken ct)
        {
            if (bodyDeclarationId != declarationId)
                return BadRequest(new { message = "Route declarationId must match body declarationId." });

            if (!await DeclarationBelongsToCompanyAsync(companyId, declarationId, ct))
                return NotFound();

            return null;
        }
    }
}
