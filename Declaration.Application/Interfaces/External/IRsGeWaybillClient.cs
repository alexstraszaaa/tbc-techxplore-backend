using Declaration.Application.DTOs.ExternalServices.RsGe;

namespace Declaration.Application.Interfaces.External
{
    public interface IRsGeWaybillClient
    {
        Task<RsGeWaybillsResponse> GetSellerWaybillsAsync(
            string tin, int month, int year, CancellationToken ct = default);

        Task<RsGeWaybillsResponse> GetBuyerWaybillsAsync(
            string tin, int month, int year, CancellationToken ct = default);
    }
}
