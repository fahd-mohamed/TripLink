using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;
using TripLink.Domain.Common;

namespace TripLink.Domain.Entities
{

    public class User : BaseEntity
    {
        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string PhoneNumber { get; set; } = null!;

        public string PasswordHash { get; set; } = null!;

        public string? ProfileImage { get; set; }

        public string NationalId { get; set; } = null!;

        public decimal Rating { get; set; }

        public bool IsVerified { get; set; }

        // Navigation Properties

        public ICollection<Trip> Trips { get; set; } = new HashSet<Trip>();

        public ICollection<Shipment> Shipments { get; set; } = new HashSet<Shipment>();

        public ICollection<ShipmentOffer> ShipmentOffers { get; set; } = new HashSet<ShipmentOffer>();

        public ICollection<Notification> Notifications { get; set; } = new HashSet<Notification>();

        public ICollection<Message> Messages { get; set; } = new HashSet<Message>();

        public ICollection<Review> ReviewsGiven { get; set; } = new HashSet<Review>();

        public ICollection<Review> ReviewsReceived { get; set; } = new HashSet<Review>();

        public ICollection<Report> ReportsCreated { get; set; } = new HashSet<Report>();

        public ICollection<Report> ReportsReceived { get; set; } = new HashSet<Report>();
        public Wallet Wallet { get; set; } = null!;
        public ICollection<ShipmentStatusHistory> ShipmentStatusHistories { get; set; }
    = new HashSet<ShipmentStatusHistory>();
        
    }
}
