namespace Declaration.Application.DTOs.Declarations.SectionDTOs
{
    public record GamblingTaxComputationResponse(
    decimal OnlineCasino_ForeignPlayerStakesMinusWinnings,
    decimal OnlineTotalizator_DomesticStakes,
    decimal MachineSalon_StakesMinusWinnings,
    decimal OnlineCasino_ForeignPlayerNet,
    decimal OnlineTotalizator_ForeignPlayerNet,
    decimal TaxableBase // computed
);
}
