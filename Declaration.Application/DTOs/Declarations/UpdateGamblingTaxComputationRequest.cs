namespace Declaration.Application.DTOs.Declarations
{
    /// <summary>Update gambling tax computation section.</summary>
    public record UpdateGamblingTaxComputationRequest(
        decimal OnlineCasino_ForeignPlayerStakesMinusWinnings,
        decimal OnlineTotalizator_DomesticStakes,
        decimal MachineSalon_StakesMinusWinnings,
        decimal OnlineCasino_ForeignPlayerNet,
        decimal OnlineTotalizator_ForeignPlayerNet
    );
}
