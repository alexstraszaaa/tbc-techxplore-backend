namespace Declaration.Application.DTOs.Declarations.SectionDTOs
{
    /// <summary>Old system tax credit correction item.</summary>
    public record OldSystemTaxCreditCorrectionResponse(
    int Id,
    int CorrectedPeriodMonth,
    int CorrectedPeriodYear,
    decimal PreviouslyClaimed_Line25_1,
    decimal PreviousPeriod_Line16_1_1
);
}
