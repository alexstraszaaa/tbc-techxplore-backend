namespace Declaration.Application.DTOs.Declarations
{
    public record AddOldSystemTaxCreditCorrectionRequest(
    int DeclarationId,
    int CorrectedPeriodMonth,
    int CorrectedPeriodYear,
    decimal PreviouslyClaimed_Line25_1,
    decimal PreviousPeriod_Line16_1_1
);
}
