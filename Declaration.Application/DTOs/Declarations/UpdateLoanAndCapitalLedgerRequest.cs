namespace Declaration.Application.DTOs.Declarations
{
    public record UpdateLoanAndCapitalLedgerRequest(
    LoanLedgerEntryRequest LoansGranted,
    LoanLedgerEntryRequest LoansReceived,
    CapitalLedgerEntryRequest CompanyCapital,
    CapitalLedgerEntryRequest CapitalInOtherCompany
);
}
