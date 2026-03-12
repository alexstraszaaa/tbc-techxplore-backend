namespace Declaration.Application.DTOs.Declarations.SectionDTOs
{
    public record OldSystemTaxCreditCorrectionResponse(
    int Id,
    int CorrectedPeriodMonth,
    int CorrectedPeriodYear,
    decimal PreviouslyClaimed_Line25_1,
    decimal PreviousPeriod_Line16_1_1
);
}
