using Declaration.Application.DTOs.Declarations;
using Declaration.Application.DTOs.Declarations.ManualInputs;

namespace Declaration.Application.Interfaces.Services.Tax
{
    public interface ITaxDeclarationService
    {
        Task<DeclarationSummaryResponse> CreateAsync(
            int companyId, CreateDeclarationRequest request, CancellationToken ct = default);

        Task<DeclarationDetailResponse?> GetByIdAsync(
            int id, CancellationToken ct = default);

        Task<IReadOnlyList<DeclarationSummaryResponse>> GetByCompanyAsync(
            int companyId, int page, int pageSize, CancellationToken ct = default);

        Task DeleteAsync(int id, CancellationToken ct = default);

        // Section updates - one method per section
        /* 
         * Each returns the full DeclarationDetailResponse so UI can
         immediately reflect computed subtotals after saving
        */

        Task<DeclarationDetailResponse> UpdateProfitDistributionAsync(int declarationId, UpdateProfitDistributionRequest request, CancellationToken ct = default);


        Task<DeclarationDetailResponse> UpdateNonBusinessExpensesAsync(
            int declarationId, UpdateNonBusinessExpensesRequest request, CancellationToken ct = default);

        Task<DeclarationDetailResponse> UpdatePaymentsToExemptPartiesAsync(
            int declarationId, UpdatePaymentsToExemptPartiesRequest request, CancellationToken ct = default);

        Task<DeclarationDetailResponse> UpdateFreeSupplyAndShortagesAsync(
            int declarationId, UpdateFreeSupplyAndShortagesRequest request, CancellationToken ct = default);

        Task<DeclarationDetailResponse> UpdateExcessRepresentationExpenseAsync(
            int declarationId, UpdateExcessRepresentationExpenseRequest request, CancellationToken ct = default);

        Task<DeclarationDetailResponse> UpdateLoanAndCapitalLedgerAsync(
            int declarationId, UpdateLoanAndCapitalLedgerRequest request, CancellationToken ct = default);

        // Optional sections
        Task<DeclarationDetailResponse> UpdateOldSystemTaxCreditAsync(
            int declarationId, UpdateOldSystemTaxCreditRequest request, CancellationToken ct = default);

        Task<DeclarationDetailResponse> AddOldSystemTaxCreditCorrectionAsync(
            int declarationId, AddOldSystemTaxCreditCorrectionRequest request, CancellationToken ct = default);

        Task<DeclarationDetailResponse> RemoveOldSystemTaxCreditCorrectionAsync(
            int declarationId, int correctionId, CancellationToken ct = default);

        Task<DeclarationDetailResponse> UpdateGamblingTaxComputationAsync(
            int declarationId, UpdateGamblingTaxComputationRequest request, CancellationToken ct = default);

        // Manual inputs for Col.22, 25.2, 27.x...
        Task<DeclarationDetailResponse> UpdateManualTaxInputsAsync(
            int declarationId, UpdateTaxComputationManualInputsRequest request, CancellationToken ct = default);

        // Calculation
        // Triggers DeclarationCalculationService, saves result, returns full detail
        Task<DeclarationDetailResponse> CalculateAsync(
            int declarationId, CancellationToken ct = default);

        // Submission
        // Validates all required sections are filled, status -> Submitted
        Task<DeclarationDetailResponse> SubmitAsync(
            int declarationId, CancellationToken ct = default);

        Task<DeclarationDetailResponse> PrefillFromBankDataAsync(
            int declarationId, CancellationToken ct = default);
    }
}
