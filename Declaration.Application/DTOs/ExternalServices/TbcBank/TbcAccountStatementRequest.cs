using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Declaration.Application.DTOs.ExternalServices.TbcBank
{
    public record TbcAccountStatementRequest(
        string AccountId,
        string PeriodFrom,  // "2026-02-01"
        string PeriodTo     // "2026-02-28"
    );
}
