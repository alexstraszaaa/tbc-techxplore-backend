namespace Declaration.Domain.Entity
{
    // Section 18
    public class PaymentsToExemptParties
    {
        public int Id { get; set; }
        public int TaxDeclarationId { get; set; }
        public TaxDeclaration TaxDeclaration { get; set; }

        // Loan-paying loan group
        // 18.1

        // 18.1.1 — purchasing a debt security (bonds...) issued by exempt party
        public decimal DebtSecurityPurchaseFromExemptParty { get; set; }

        // 18.1.2 — contractual penalty or fine paid to exempt party
        public decimal PenaltyPaidToExemptParty { get; set; }

        // 18.1.3 — advance payment to exempt party
        // taxed now; reversed in Col.27.2 when goods/services received
        public decimal AdvancePaidToExemptParty { get; set; }

        // 18.1.4 — loan issued to exempt party, or purchasing a claim against them
        // taxed now; reversed in Col.27.2 when loan repaid
        public decimal LoanOrClaimAcquisitionFromExemptParty { get; set; }

        // 18.1.5 — loss from transferring or waiving a claim against exempt party
        public decimal ClaimTransferLossToExemptParty { get; set; }

        // 18.2

        // Capital contribution or share/quota purchase in a non-resident
        // or tax-exempt company
        public decimal CapitalContributionOrSharePurchaseInNonResident { get; set; }

        // 18.3

        // Loan to an individual partner or non-resident partner,
        // or securing their third-party loan with company bank funds
        public decimal LoanToIndividualOrNonResidentPartner { get; set; }

        // 18.3 (optional for only banks, credit unions, MFOs)

        // Bank/MFO/credit lender issuing loan to a qualifying partner
        // (non-resident partner, exempt partner, or partner with ≥1% stake)
        public decimal? BankLoanToQualifyingPartner { get; set; }

        // Total
        public decimal Total =>
            DebtSecurityPurchaseFromExemptParty +
            PenaltyPaidToExemptParty +
            AdvancePaidToExemptParty +
            LoanOrClaimAcquisitionFromExemptParty +
            ClaimTransferLossToExemptParty +
            CapitalContributionOrSharePurchaseInNonResident +
            LoanToIndividualOrNonResidentPartner +
            (BankLoanToQualifyingPartner ?? 0);
    }
}
