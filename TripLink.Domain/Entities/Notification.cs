using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TripLink.Domain.Common;
using TripLink.Domain.Enums;

namespace TripLink.Domain.Entities
{
    public class Notification : BaseEntity
    {
        public int UserId { get; set; }

        public string Title { get; set; } = null!;

        public string Body { get; set; } = null!;

        public NotificationType Type { get; set; }

        public bool IsRead { get; set; }

        // Navigation Properties
        public User User { get; set; } = null!;
    }
}
