using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TripLink.Domain.Common;

namespace TripLink.Domain.Entities
{

    public class Trip : BaseEntity
    {
        public int TravelerId { get; set; }

        public string FromCountry { get; set; } = null!;

        public string FromCity { get; set; } = null!;

        public string ToCountry { get; set; } = null!;

        public string ToCity { get; set; } = null!;

        public DateOnly DepartureDate { get; set; }

        public TimeOnly DepartureTime { get; set; }

        public string TransportationType { get; set; } = null!;

        public decimal AvailableWeight { get; set; }

        public decimal RemainingWeight { get; set; }

        public string? Description { get; set; }

        public string Status { get; set; } = null!;

        // Navigation Properties

        public User Traveler { get; set; } = null!;

        public ICollection<ShipmentOffer> ShipmentOffers { get; set; } = new HashSet<ShipmentOffer>();
    }
}
