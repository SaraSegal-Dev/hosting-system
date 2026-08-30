using HostingSystem.Core.Enums;
using HostingSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hosting_System.Core.Models
{
    public class Booking
    {
        [Key]
        public int Id { get; set; }

        public int ListingId { get; set; }
        [ForeignKey("ListingId")]
        public HostingListing HostingList { get; set; }

        public int InitiatorId { get; set; }
        [ForeignKey("InitiatorId")]
        public User Initiator { get; set; }

        public BookingStatus Status { get; set; } = BookingStatus.Pending;

        public string Note { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}
