namespace Declaration.Application.DTOs.Declarations
{
    public record UpdateGamblingTaxComputationRequest(
    int DeclarationId,
    decimal OnlineCasino_ForeignPlayerStakesMinusWinnings,
    decimal OnlineTotalizator_DomesticStakes,
    decimal MachineSalon_StakesMinusWinnings,
    decimal OnlineCasino_ForeignPlayerNet,
    decimal OnlineTotalizator_ForeignPlayerNet
);
}
