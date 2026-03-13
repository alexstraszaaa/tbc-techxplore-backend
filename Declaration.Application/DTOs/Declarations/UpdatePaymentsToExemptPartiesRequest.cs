namespace Declaration.Application.DTOs.Declarations
{
    /// <summary>Update payments to exempt parties section.</summary>
    public record UpdatePaymentsToExemptPartiesRequest(
    decimal DebtSecurityPurchaseFromExemptParty,
    decimal PenaltyPaidToExemptParty,
    decimal AdvancePaidToExemptParty,
    decimal LoanOrClaimAcquisitionFromExemptParty,
    decimal ClaimTransferLossToExemptParty,
    decimal CapitalContributionOrSharePurchaseInNonResident,
    decimal LoanToIndividualOrNonResidentPartner,
    decimal? BankLoanToQualifyingPartner   // null if not a bank/MFO
);
}
