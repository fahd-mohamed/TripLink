using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TripLink.Domain.Common;
namespace TripLink.Domain.Entities
{
    public class    Wallet : BaseEntity
    {
        public decimal Balance { get; set; } = 0;

        // FK
        public int UserId { get; set; }

        // Navigation Property
        public User User { get; set; } = null!;

        // Navigation Property
        public ICollection<WalletTransaction> Transactions { get; set; }
            = new HashSet<WalletTransaction>();
    }
}
 
