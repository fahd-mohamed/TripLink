using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TripLink.Domain.Enums
{

    public enum TransactionType
    {
        Deposit = 1,
        Withdraw,
        Transfer,
        Payment,
        Refund,
        Commission
    }
 
}
