using Declaration.Domain.Enums;
using static System.Collections.Specialized.BitVector32;

namespace Declaration.Domain.Entity
{
    public class Declaration
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public Company Company { get; set; }

        public int Month { get; set; }   // 1–12
        public int Year { get; set; }
        // Draft, Submitted
        public DeclarationStatus Status { get; set; } 
        public DateTime CreatedAt { get; set; }

        // ნავიგაცია
        public Section16 Section16 { get; set; }
        public Section17 Section17 { get; set; }
        public Section18 Section18 { get; set; }
        public Section19 Section19 { get; set; }
        public Section20 Section20 { get; set; }
        public Appendix1 Appendix1 { get; set; }
        public List<Appendix1Correction> Appendix1Corrections { get; set; }
        public Appendix3 Appendix3 { get; set; }
        public ComputedResults ComputedResults { get; set; }
    }
}
