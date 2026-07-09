using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TripLink.Domain.Common;
using TripLink.Domain.Enums;

namespace TripLink.Domain.Entities
{

    public class Message : BaseEntity
    {
        public int ConversationId { get; set; }

        public int SenderId { get; set; }

        public string Content { get; set; } = null!;

        public MessageType MessageType { get; set; }

        public DateTime SentAt { get; set; }

        public bool IsRead { get; set; }

        // Navigation Properties
        public Conversation Conversation { get; set; } = null!;

        public User Sender { get; set; } = null!;
    }
}
