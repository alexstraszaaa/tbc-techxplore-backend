namespace Declaration.Domain.Enums
{
    public enum CompanyTaxStatus
    {
        StandardResident,           // 15%
        InternationalCompany,       // 5% Article 97, part 1 and 3
        VirtualZone,                // 5%  — profit from foreign clients only
        FreeIndustrialZone,         // 0%
        NonResidentPermanentEstablishment // 15% — but different base
    }
}
