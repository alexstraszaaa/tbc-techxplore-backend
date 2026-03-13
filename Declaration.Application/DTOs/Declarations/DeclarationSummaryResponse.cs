using Declaration.Domain.Enums;

namespace Declaration.Application.DTOs.Declarations
{
    // lightweight for lists
    public record DeclarationSummaryResponse(
    int Id,
    int CompanyId,
    string CompanyName,
    int Month,
    int Year,
    DeclarationStatus Status,
    decimal? TaxDue, // null until calculated
    decimal? TaxRefund,
    DateTime CreatedAt
);
}
