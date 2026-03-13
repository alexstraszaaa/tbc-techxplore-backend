using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Declaration.Application.DTOs.ExternalServices.RsGe
{
    public record RsGeWaybill(
        int Id,
        int Type,
        string CreateDate,
        string BuyerTin,
        string BuyerName,
        string StartAddress,
        string EndAddress,
        decimal FullAmount,
        string WaybillNumber,
        int Status,  // 0=saved, 1=active, 2=closed, -1=deleted, -2=cancelled
        string? BeginDate,
        string? CloseDate
    );
}
