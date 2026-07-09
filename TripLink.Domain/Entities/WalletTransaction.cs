using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TripLink.Domain.Common;
using TripLink.Domain.Enums;

namespace TripLink.Domain.Entities
{

    public class WalletTransaction : BaseEntity
    {
        public int WalletId { get; set; }

        public Wallet Wallet { get; set; } = null!;

        public decimal Amount { get; set; }

        public decimal BalanceAfterTransaction { get; set; }

        public TransactionType Type { get; set; }

        public string Description { get; set; } = string.Empty;

        public string? ReferenceNumber { get; set; }
    }
}
