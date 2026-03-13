using Declaration.Application.DTOs.Tax;
using Declaration.Application.Interfaces.Services.Tax;
using System.Net.Http.Json;
using System.Text.Json;


namespace Declaration.Application.Services.External
{
    public class RsGeTaxpayerLookupService : ITaxpayerLookupService
    {
        private readonly HttpClient _http;

        public RsGeTaxpayerLookupService(HttpClient http) => _http = http;

        public async Task<TaxpayerInfo?> LookupByIdentificationCodeAsync(string identificationCode, CancellationToken ct = default)
        {
            var response = await _http.PostAsJsonAsync(
                "https://xdata.rs.ge/TaxPayer/RSPublicInfo",
                new { IdentCode = identificationCode }, ct);

            if (!response.IsSuccessStatusCode) return null;

            var json = await response.Content.ReadAsStringAsync(ct);
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            // Error response is an object with "Status" int, success is an array
            if (root.ValueKind != JsonValueKind.Array || root.GetArrayLength() == 0)
                return null;

            var item = root[0];

            // Check it's not an error object
            if (!item.TryGetProperty("FullName", out var fullName))
                return null;

            return new TaxpayerInfo(
                Name: fullName.GetString() ?? string.Empty,
                NaceCode: null,        // not provided by rs.ge
                ActivityType: item.TryGetProperty("RegisteredSubject", out var rs)
                    ? rs.GetString() : null,
                Address: null          // not provided by rs.ge
            );
        }
    }
}
