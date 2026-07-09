using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TripLink.Domain.Common;
using TripLink.Domain.Enums;

namespace TripLink.Domain.Entities
{

    public class Report : BaseEntity
    {
        public int ReporterId { get; set; }

        public int ReportedUserId { get; set; }

        public int ShipmentId { get; set; }

        public string Reason { get; set; } = null!;

        public ReportStatus Status { get; set; }

        // Navigation Properties
        public User Reporter { get; set; } = null!;

        public User ReportedUser { get; set; } = null!;

        public Shipment Shipment { get; set; } = null!;
    }
}
