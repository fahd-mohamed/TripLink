using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TripLink.Domain.Common;

namespace TripLink.Domain.Entities
{

    public class ShipmentOffer : BaseEntity
    {
        public int ShipmentId { get; set; }

        public int TripId { get; set; }

        public int TravelerId { get; set; }

        public decimal OfferPrice { get; set; }

        public string Status { get; set; } = null!;

        // Navigation Properties

        public Shipment Shipment { get; set; } = null!;

        public Trip Trip { get; set; } = null!;

        public User Traveler { get; set; } = null!;
        
    }
}
