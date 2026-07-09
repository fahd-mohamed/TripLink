using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TripLink.Domain.Common;
using TripLink.Domain.Enums;

namespace TripLink.Domain.Entities
{

    public class ShipmentStatusHistory : BaseEntity
    {
        public int ShipmentId { get; set; }

        public ShipmentStatus Status { get; set; }

        public int ChangedByUserId { get; set; }

        public DateTime ChangedAt { get; set; }

        // Navigation Properties
        public Shipment Shipment { get; set; } = null!;

        public User ChangedByUser { get; set; } = null!;

    }
}
