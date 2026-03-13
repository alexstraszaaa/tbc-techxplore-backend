using Declaration.Application.DTOs.ExternalServices.RsGe;
using Declaration.Application.Interfaces.External;

namespace Declaration.Infrastructure.Integrations.Mocks.RsGe
{
    public sealed class MockRsGeWaybillClient : IRsGeWaybillClient
    {
        public Task<RsGeWaybillsResponse> GetSellerWaybillsAsync(
            string tin, int month, int year, CancellationToken ct = default)
            => Task.FromResult(new RsGeWaybillsResponse(new List<RsGeWaybill>
            {
                // Normal closed waybill - goods delivered
                new(1001, 2, $"{year}-{month:D2}-05", "12345678910", "შპს მყიდველი",
                    "თბილისი, საბურთალო", "თბილისი, ვაკე",
                    FullAmount: 5000m, "0000001001", Status: 2,
                    BeginDate: $"{year}-{month:D2}-05", CloseDate: $"{year}-{month:D2}-05"),

                // Cancelled waybill - goods sent but returned = shortage candidate
                new(1002, 2, $"{year}-{month:D2}-10", "98765432109", "ფიზიკური პირი",
                    "თბილისი, ისანი", "რუსთავი",
                    FullAmount: 2500m, "0000001002", Status: -2,
                    BeginDate: $"{year}-{month:D2}-10", CloseDate: null),

                // Active waybill - goods in transit, not yet closed = outstanding receivable
                new(1003, 1, $"{year}-{month:D2}-20", "11122233344", "შპს პარტნიორი",
                    "თბილისი, გლდანი", "მცხეთა",
                    FullAmount: 3200m, "0000001003", Status: 1,
                    BeginDate: $"{year}-{month:D2}-20", CloseDate: null),

                // Free supply - buyer TIN is individual (11 digits) with zero amount
                new(1004, 3, $"{year}-{month:D2}-15", "55566677788", "ფიზიკური პირი",
                    "თბილისი, სამგორი", "თბილისი, დიდუბე",
                    FullAmount: 1800m, "0000001004", Status: 2,
                    BeginDate: $"{year}-{month:D2}-15", CloseDate: $"{year}-{month:D2}-15"),
            }));

        public Task<RsGeWaybillsResponse> GetBuyerWaybillsAsync(
            string tin, int month, int year, CancellationToken ct = default)
            => Task.FromResult(new RsGeWaybillsResponse(new List<RsGeWaybill>
            {
            // Received goods with no VAT invoice counterpart = undocumented expense
            new(2001, 2, $"{year}-{month:D2}-08", "20685812345", "შპს მომწოდებელი",
                "ბათუმი", "თბილისი",
                FullAmount: 4500m, "0000002001", Status: 2,
                BeginDate: $"{year}-{month:D2}-08", CloseDate: $"{year}-{month:D2}-08"),
            }));
    }
}
