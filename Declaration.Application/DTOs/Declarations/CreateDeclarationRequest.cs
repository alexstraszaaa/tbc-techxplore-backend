namespace Declaration.Application.DTOs.Declarations
{
    public record CreateDeclarationRequest(
        int CompanyId,
        int Month,
        int Year
);
}
