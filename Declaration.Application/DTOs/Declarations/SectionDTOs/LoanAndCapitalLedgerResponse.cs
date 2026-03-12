namespace Declaration.Application.DTOs.Declarations.SectionDTOs
{
    public record LoanAndCapitalLedgerResponse(
    LoanLedgerEntryResponse LoansGranted,
    LoanLedgerEntryResponse LoansReceived,
    CapitalLedgerEntryResponse CompanyCapital,
    CapitalLedgerEntryResponse CapitalInOtherCompany
);
}
