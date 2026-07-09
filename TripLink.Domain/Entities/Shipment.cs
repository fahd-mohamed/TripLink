using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TripLink.Domain.Common;

namespace TripLink.Domain.Entities
{

    public class Shipment : BaseEntity
    {
        public int SenderId { get; set; }

        public int CategoryId { get; set; }

        public string Title { get; set; } = null!;

        public string Description { get; set; } = null!;

        public decimal Weight { get; set; }

        public decimal Length { get; set; }

        public decimal Width { get; set; }

        public decimal Height { get; set; }

        public string PickupCountry { get; set; } = null!;

        public string PickupCity { get; set; } = null!;

        public string PickupAddress { get; set; } = null!;

        public string DeliveryCountry { get; set; } = null!;

        public string DeliveryCity { get; set; } = null!;

        public string DeliveryAddress { get; set; } = null!;

        public decimal ExpectedPrice { get; set; }

        public string Status { get; set; } = null!;

        // Navigation Properties

        public User Sender { get; set; } = null!;

        public PackageCategory Category { get; set; } = null!;

        public ICollection<ShipmentOffer> ShipmentOffers { get; set; } = new HashSet<ShipmentOffer>();

        public ICollection<ShipmentStatusHistory> StatusHistory { get; set; } = new HashSet<ShipmentStatusHistory>();

        public ICollection<Review> Reviews { get; set; } = new HashSet<Review>();

        public Conversation? Conversation { get; set; }

        public Payment? Payment { get; set; }
    }
}
