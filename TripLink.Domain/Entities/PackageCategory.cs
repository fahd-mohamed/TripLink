using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TripLink.Domain.Common;

namespace TripLink.Domain.Entities
{

    public class PackageCategory : BaseEntity
    {
        public string Name { get; set; } = null!;

        // Navigation Properties
        public ICollection<Shipment> Shipments { get; set; }
            = new HashSet<Shipment>();
    }
}
