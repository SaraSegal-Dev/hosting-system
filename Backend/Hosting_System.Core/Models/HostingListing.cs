using HostingSystem.Core.Enums;
using NetTopologySuite.Geometries;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HostingSystem.Core.Models
{
    public class HostingListing
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public ListingType Listing { get; set; } 

        [Required]
        public DateTime Date { get; set; }

        public int GuestCount { get; set; }

        public Point Location { get; set; }

        public string FullAddress { get; set; }

        public string City { get; set; }

        public GuestType TargetType { get; set; }

        public Sector HostingSector { get; set; } 

        public Status Status { get; set; } = Status.Open;

        public string Description { get; set; } = string.Empty;

        [Required]
        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public User? User { get; set; }
    }
}
