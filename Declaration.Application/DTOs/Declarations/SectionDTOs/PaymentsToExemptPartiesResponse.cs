
namespace Declaration.Application.DTOs.Declarations.SectionDTOs
{
    /// <summary>Payments to exempt parties section values.</summary>
    public record PaymentsToExemptPartiesResponse(
    decimal DebtSecurityPurchaseFromExemptParty,
    decimal PenaltyPaidToExemptParty,
    decimal AdvancePaidToExemptParty,
    decimal LoanOrClaimAcquisitionFromExemptParty,
    decimal ClaimTransferLossToExemptParty,
    decimal CapitalContributionOrSharePurchaseInNonResident,
    decimal LoanToIndividualOrNonResidentPartner,
    decimal? BankLoanToQualifyingPartner,
    decimal Total // computed
);
}
