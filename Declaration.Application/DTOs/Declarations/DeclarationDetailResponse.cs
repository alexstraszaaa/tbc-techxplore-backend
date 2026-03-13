using Declaration.Application.DTOs.Declarations.Audit;
using Declaration.Application.DTOs.Declarations.SectionDTOs;
using Declaration.Domain.Enums;

namespace Declaration.Application.DTOs.Declarations
{
    /// <summary>Full declaration payload used for details/edit screens.</summary>
    // Full — for editing/viewing a single declaration
    public record DeclarationDetailResponse(
    int Id,
    int CompanyId,
    string CompanyName,
    int Month,
    int Year,
    DeclarationStatus Status,
    DateTime CreatedAt,

    ProfitDistributionResponse ProfitDistribution,
    NonBusinessExpensesResponse NonBusinessExpenses,
    PaymentsToExemptPartiesResponse PaymentsToExemptParties,
    FreeSupplyAndShortagesResponse FreeSupplyAndShortages,
    ExcessRepresentationExpenseResponse ExcessRepresentationExpense,
    LoanAndCapitalLedgerResponse LoanAndCapitalLedger,

    // Nullable — only present when relevant
    OldSystemTaxCreditResponse? OldSystemTaxCredit,
    IReadOnlyList<OldSystemTaxCreditCorrectionResponse> OldSystemTaxCreditCorrections,
    AuditBasedTaxReductionResponse? AuditBasedTaxReduction,
    GamblingTaxComputationResponse? GamblingTaxComputation,

    // Null until Calculate() is called
    TaxComputationResponse? TaxComputation
);
}
