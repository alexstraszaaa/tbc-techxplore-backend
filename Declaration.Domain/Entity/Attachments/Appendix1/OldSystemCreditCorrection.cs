using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Declaration.Domain.Entity.Attachments.Appendix1
{
    // appendix 1
    public class OldSystemCreditCorrection
    {
        public int Id { get; set; }
        public int TaxDeclarationId { get; set; }

        // Part 1 - Table of previous periods
        public List<OldSystemCreditCorrectionPeriod> PriorPeriods { get; set; }

        // Part 2 II — Same columns as in Appendix 1
        // Col.1
        public decimal TotalTaxableDividend { get; set; }
        // Col.2
        public decimal TaxPaidInOldSystem { get; set; }
        // Col.3
        public decimal NetProfitInOldSystem { get; set; }
        // Col.4
        public decimal SharesTransferredInLieuOfDividend { get; set; }
        // Col.5
        public decimal CreditableAmount =>
            (NetProfitInOldSystem - SharesTransferredInLieuOfDividend) == 0
                ? 0
                : Math.Round(
                    TotalTaxableDividend * TaxPaidInOldSystem /
                    (NetProfitInOldSystem - SharesTransferredInLieuOfDividend),
                    2);

        // Part III — დამატებ. ჩასათვ. თანხა ⚙️
        // = max(0, II.სტ.5 − I.სვ.2_ჯამი), მაგ. ≤ (I.სვ.3_ჯამი×15/85 − I.სვ.2_ჯამი)
        public decimal AdditionalCreditableAmount { get; set; }
    }
}
