namespace Declaration.Application.DTOs.Declarations.SectionDTOs
{
    /// <summary>Loan and capital ledger section values.</summary>
    public record LoanAndCapitalLedgerResponse(
    LoanLedgerEntryResponse LoansGranted,
    LoanLedgerEntryResponse LoansReceived,
    CapitalLedgerEntryResponse CompanyCapital,
    CapitalLedgerEntryResponse CapitalInOtherCompany
);
}
