namespace Declaration.Application.DTOs.Company
{
    /// <summary>Register a company by tax identification number.</summary>
    /// <param name="Tin">Tax identification number. Example: 204495365.</param>
    public record RegisterCompanyByTinRequest(string Tin);
}
