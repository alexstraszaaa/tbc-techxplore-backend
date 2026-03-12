using Declaration.Domain.Entity;

namespace Declaration.Domain.Entity.Attachments.Appendix2
{
    public class GamblingTaxComputation
    {
        public int Id { get; set; }
        public int TaxDeclarationId { get; set; }
        public TaxDeclaration TaxDeclaration { get; set; }

        // Col.1 - The amount of the difference between the bets received and the winnings paid out during the reporting month of electronic gambling games
        public decimal ElectronicCasinoNetStakesDomestic { get; set; }

        // Col.2 — The total amount of bets received by the organizer of totalizator games in this part of the activity in an electronic form during the reporting month
        public decimal ElectronicTotalizatorStakesDomestic { get; set; }

        // Col.3 — The amount of the difference between the bets received and the winnings paid out by the person operating the slot machine parlor during the reporting month in this part of the activity
        public decimal SlotMachineNetStakes { get; set; }

        // Col.4
        public decimal ElectronicCasinoNetStakesForeign { get; set; }

        // Col.5
        public decimal ElectronicTotalizatorNetStakesForeign { get; set; }

        // შუმ
        public decimal TotalTaxableBase =>
            ElectronicCasinoNetStakesDomestic + ElectronicTotalizatorStakesDomestic +
            SlotMachineNetStakes + ElectronicCasinoNetStakesForeign +
            ElectronicTotalizatorNetStakesForeign;
    }
}


