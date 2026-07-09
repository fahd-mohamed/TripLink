using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TripLink.Domain.Common;

namespace TripLink.Domain.Entities
{

    public class Conversation : BaseEntity
    {
        public int ShipmentId { get; set; }

        // Navigation Properties
        public Shipment Shipment { get; set; } = null!;

        public ICollection<Message> Messages { get; set; }
            = new HashSet<Message>();
    }
}
