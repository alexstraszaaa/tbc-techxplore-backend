namespace Declaration.Domain.Entity
{
    public class GamblingTaxComputation
    {
        public int Id { get; set; }
        public int TaxDeclarationId { get; set; }
        public TaxDeclaration TaxDeclaration { get; set; }

        // Row 1
        // Online casino operator: stakes received from foreign players
        // minus winnings paid to those foreign players
        public decimal OnlineCasino_ForeignPlayerStakesMinusWinnings { get; set; }

        // Row 2
        // Online totalizator operator: total stakes received
        // (excludes foreign player stakes — those are in row 5)
        public decimal OnlineTotalizator_DomesticStakes { get; set; }

        // Row 3
        // Gambling machine salon: stakes received minus winnings paid
        public decimal MachineSalon_StakesMinusWinnings { get; set; }

        // Row 4
        // Online casino operator: stakes from foreign players minus
        // winnings paid to those foreign players specifically
        public decimal OnlineCasino_ForeignPlayerNet { get; set; }

        // Row 5
        // Online totalizator: stakes from foreign players minus
        // winnings paid to those foreign players
        public decimal OnlineTotalizator_ForeignPlayerNet { get; set; }

        // ─── Total ───────────────────────────────────────────────────────────
        public decimal TaxableBase =>
            OnlineCasino_ForeignPlayerStakesMinusWinnings +
            OnlineTotalizator_DomesticStakes +
            MachineSalon_StakesMinusWinnings +
            OnlineCasino_ForeignPlayerNet +
            OnlineTotalizator_ForeignPlayerNet;

        // Notes from the form:
        // - Free bets used by players ARE included in stakes
        // - Player-to-player bets (where operator doesn't take a stake) are NOT included
    }
}
