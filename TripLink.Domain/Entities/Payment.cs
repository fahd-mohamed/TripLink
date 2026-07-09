using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TripLink.Domain.Common;
using TripLink.Domain.Enums;

namespace TripLink.Domain.Entities
{

    public class Payment : BaseEntity
    {
        public int ShipmentId { get; set; }

        public decimal Amount { get; set; }

        public decimal Commission { get; set; }

        public string PaymentMethod { get; set; } = null!;

        public string TransactionId { get; set; } = null!;

        public PaymentStatus Status { get; set; }

        public DateTime? PaidAt { get; set; }

        // Navigation Properties
        public Shipment Shipment { get; set; } = null!;
    }
}
