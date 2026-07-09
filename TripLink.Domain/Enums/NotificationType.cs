using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TripLink.Domain.Enums
{
    public enum NotificationType
    {
        OfferReceived,
        OfferAccepted,
        OfferRejected,
        PaymentCompleted,
        ShipmentDelivered,
        NewMessage,
        General
    }
}
