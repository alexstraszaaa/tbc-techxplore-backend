namespace Declaration.Application.DTOs.Declarations
{
    /// <summary>Update loan and capital ledger section.</summary>

    public record UpdateLoanAndCapitalLedgerRequest(
        LoanLedgerEntryRequest LoansGranted,
        LoanLedgerEntryRequest LoansReceived,
        CapitalLedgerEntryRequest CompanyCapital,
        CapitalLedgerEntryRequest CapitalInOtherCompany
    );
}
