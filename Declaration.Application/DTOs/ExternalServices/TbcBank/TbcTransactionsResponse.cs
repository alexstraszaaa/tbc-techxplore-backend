using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Declaration.Application.DTOs.ExternalServices.TbcBank
{
    public record TbcTransactionsResponse(
        List<TbcTransaction> Transactions
    );
}
