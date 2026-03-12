using Declaration.Application.DTOs.Declarations;
using Declaration.Application.DTOs.Declarations.Audit;
using Declaration.Application.DTOs.Declarations.ManualInputs;
using Declaration.Application.Interfaces.Services.Tax;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Declaration.API.Controllers
{
    [ApiController]
    [Route("api/companies/{companyId:int}/declarations")]
    [Authorize(Policy = "CompanyAccess")]

    public class TaxDeclarationsController : ControllerBase
    {
        private readonly ITaxDeclarationService _service;
        public TaxDeclarationsController(ITaxDeclarationService service) => _service = service;

        [HttpPost]
        public async Task<IActionResult> Create([FromRoute] int companyId, [FromBody] CreateDeclarationRequest request, CancellationToken ct)
        {
            request = request with { CompanyId = companyId };
            var result = await _service.CreateAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { companyId, id = result.Id }, result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id, CancellationToken ct)
        {
            var result = await _service.GetByIdAsync(id, ct);
            return result is null ? NotFound() : Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetByCompany(
            [FromRoute] int companyId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken ct = default)
        => Ok(await _service.GetByCompanyAsync(companyId, page, pageSize, ct));

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            await _service.DeleteAsync(id, ct);
            return NoContent();
        }

        // Section updates
        [HttpPut("profit-distribution")]
        public async Task<IActionResult> UpdateProfitDistribution(
            UpdateProfitDistributionRequest request, CancellationToken ct)
            => Ok(await _service.UpdateProfitDistributionAsync(request, ct));

        [HttpPut("non-business-expenses")]
        public async Task<IActionResult> UpdateNonBusinessExpenses(
            UpdateNonBusinessExpensesRequest request, CancellationToken ct)
            => Ok(await _service.UpdateNonBusinessExpensesAsync(request, ct));

        [HttpPut("payments-to-exempt-parties")]
        public async Task<IActionResult> UpdatePaymentsToExemptParties(
            UpdatePaymentsToExemptPartiesRequest request, CancellationToken ct)
            => Ok(await _service.UpdatePaymentsToExemptPartiesAsync(request, ct));

        [HttpPut("free-supply-and-shortages")]
        public async Task<IActionResult> UpdateFreeSupplyAndShortages(
            UpdateFreeSupplyAndShortagesRequest request, CancellationToken ct)
            => Ok(await _service.UpdateFreeSupplyAndShortagesAsync(request, ct));

        [HttpPut("excess-representation-expense")]
        public async Task<IActionResult> UpdateExcessRepresentationExpense(
            UpdateExcessRepresentationExpenseRequest request, CancellationToken ct)
            => Ok(await _service.UpdateExcessRepresentationExpenseAsync(request, ct));

        [HttpPut("loan-and-capital-ledger")]
        public async Task<IActionResult> UpdateLoanAndCapitalLedger(
            UpdateLoanAndCapitalLedgerRequest request, CancellationToken ct)
            => Ok(await _service.UpdateLoanAndCapitalLedgerAsync(request, ct));

        [HttpPut("old-system-tax-credit")]
        public async Task<IActionResult> UpdateOldSystemTaxCredit(
            UpdateOldSystemTaxCreditRequest request, CancellationToken ct)
            => Ok(await _service.UpdateOldSystemTaxCreditAsync(request, ct));

        [HttpPost("old-system-tax-credit-correction")]
        public async Task<IActionResult> AddOldSystemTaxCreditCorrection(
            AddOldSystemTaxCreditCorrectionRequest request, CancellationToken ct)
            => Ok(await _service.AddOldSystemTaxCreditCorrectionAsync(request, ct));

        [HttpDelete("{declarationId}/old-system-tax-credit-correction/{correctionId}")]
        public async Task<IActionResult> RemoveOldSystemTaxCreditCorrection(
            int declarationId, int correctionId, CancellationToken ct)
            => Ok(await _service.RemoveOldSystemTaxCreditCorrectionAsync(declarationId, correctionId, ct));

        [HttpPut("gambling-tax-computation")]
        public async Task<IActionResult> UpdateGamblingTaxComputation(
            UpdateGamblingTaxComputationRequest request, CancellationToken ct)
            => Ok(await _service.UpdateGamblingTaxComputationAsync(request, ct));

        //[HttpPut("audit-based-tax-reduction")]
        //public async Task<IActionResult> UpdateAuditBasedTaxReduction(
        //    UpdateAuditBasedTaxReductionRequest request, CancellationToken ct)
        //    => Ok(await _service.UpdateAuditBasedTaxReductionAsync(request, ct));

        [HttpPut("manual-tax-inputs")]
        public async Task<IActionResult> UpdateManualTaxInputs(
            UpdateTaxComputationManualInputsRequest request, CancellationToken ct)
            => Ok(await _service.UpdateManualTaxInputsAsync(request, ct));

        // Calculate + Submit
        [HttpPost("{id}/calculate")]
        public async Task<IActionResult> Calculate(int id, CancellationToken ct)
            => Ok(await _service.CalculateAsync(id, ct));

        [HttpPost("{id}/submit")]
        public async Task<IActionResult> Submit(int id, CancellationToken ct)
            => Ok(await _service.SubmitAsync(id, ct));
    }
}
