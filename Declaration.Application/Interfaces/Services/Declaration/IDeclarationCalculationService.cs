using Declaration.Domain.Entity;

namespace Declaration.Application.Interfaces.Services.Declaration
{
    public interface IDeclarationCalculationService
    {
        TaxComputation Calculate(TaxDeclaration declaration);
    }
}
