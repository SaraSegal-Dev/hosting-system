using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hosting_System.Core.Resources
{
    using global::HostingSystem.Core.Enums;
    using System;
    using System.ComponentModel.DataAnnotations;

    namespace HostingSystem.Core.Resources
    {
        public class BookingResource
        {
            public int? Id { get; set; }

            [Required(ErrorMessage = "Listing ID is required.")]
            public int ListingId { get; set; }

            [Required(ErrorMessage = "Initiator ID is required.")]
            public int InitiatorId { get; set; }
            public string Note { get; set; } = string.Empty;        
            [Required]
            public BookingStatus Status { get; set; }
            public DateTime CreatedAt { get; set; }
             
            public DateTime? date { get; set; }
            public string? FullAddress { get; set; }

            public int? Listing { get; set; }
            public string? InitiatorName { get; set; }

            public string? ReceiverName { get; set; }
        }
    }
}
