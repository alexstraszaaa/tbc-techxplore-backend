namespace Declaration.Domain.Entity.Attachments.Appendix1.Part6
{
    // Appendix 1^6
    public class InternationalCompanyDistribution
    {
        public int Id { get; set; }
        public int TaxDeclarationId { get; set; }

        public List<InternationalCompanyDistributionYear> Years { get; set; }
    }
}
