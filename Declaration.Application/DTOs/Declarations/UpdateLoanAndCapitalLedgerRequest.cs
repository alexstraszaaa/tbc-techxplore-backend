namespace Declaration.Application.DTOs.Declarations
{
    public record UpdateLoanAndCapitalLedgerRequest(
    int DeclarationId,
    LoanLedgerEntryRequest LoansGranted,
    LoanLedgerEntryRequest LoansReceived,
    CapitalLedgerEntryRequest CompanyCapital,
    CapitalLedgerEntryRequest CapitalInOtherCompany
);
}
