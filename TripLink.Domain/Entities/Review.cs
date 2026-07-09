using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TripLink.Domain.Common;

namespace TripLink.Domain.Entities
{

    public class Review : BaseEntity
    {
        public int ShipmentId { get; set; }

        public int ReviewerId { get; set; }

        public int ReviewedUserId { get; set; }

        public byte Rate { get; set; }

        public string? Comment { get; set; }

        // Navigation Properties
        public Shipment Shipment { get; set; } = null!;

        public User Reviewer { get; set; } = null!;

        public User ReviewedUser { get; set; } = null!;
    }
}
