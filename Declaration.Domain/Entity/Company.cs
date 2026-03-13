using Declaration.Domain.Enums;

namespace Declaration.Domain.Entity
{
    public class Company
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string TaxIdentificationNumber { get; set; }
        public CompanyStatus Status { get; set; }
        public CompanyTaxStatus TaxStatus { get; set; }
        public string Address { get; set; }
        public string ActivityType { get; set; }
        public string NaceCode { get; set; }
    }
}
