namespace Declaration.Application.DTOs.Declarations
{
    /// <summary>Add old system tax credit correction item.</summary>
    public record AddOldSystemTaxCreditCorrectionRequest(
        int CorrectedPeriodMonth,
        int CorrectedPeriodYear,
        decimal PreviouslyClaimed_Line25_1,
        decimal PreviousPeriod_Line16_1_1
    );
}
