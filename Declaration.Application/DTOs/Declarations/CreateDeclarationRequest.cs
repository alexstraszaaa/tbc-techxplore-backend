namespace Declaration.Application.DTOs.Declarations
{
    /// <summary>Create declaration request.</summary>
    /// <param name="Month">Month in range 1-12. Example: 3.</param>
    /// <param name="Year">Year in range 2017-2100. Example: 2026.</param>
    public record CreateDeclarationRequest(
        int Month,
        int Year
);
}
