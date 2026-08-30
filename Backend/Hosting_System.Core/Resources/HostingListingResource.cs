using HostingSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HostingSystem.Core.Resources
{
    public class HostingListingResource
    {
        public int? Id { get; set; }

        
        public DateTime Date { get; set; }

        public string? Name { get; set; }

        public string? Telephone { get; set; }

        public string? Email { get; set; }

        [Required(ErrorMessage = "Latitude is required.")]
        [Range(-90.0, 90.0, ErrorMessage = "Latitude must be between -90 and 90.")]
        public double Latitude { get; set; }

        [Required(ErrorMessage = "Longitude is required.")]
        [Range(-180.0, 180.0, ErrorMessage = "Longitude must be between -180 and 180.")]
        public double Longitude { get; set; }

        [Required(ErrorMessage = "Full address is required.")]
        public string FullAddress { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "Guest count is required.")]
        public int GuestCount { get; set; }

        [Required]
        [Range(1, 3, ErrorMessage = "Please select a valid Target Type.")]
        public int TargetType { get; set; }

        [Required]
        [Range(1, 3, ErrorMessage = "Please select a valid Status.")]
        public int Status { get; set; }

        [Required]
        [Range(1, 4, ErrorMessage = "Please select a valid Sector.")]
        public int HostingSector { get; set; }

        [Required]
        [Range(1, 2, ErrorMessage = "Please select a valid Listing.")]
        public int Listing { get; set; }

        public string? Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "User ID is required.")]
        public int UserId { get; set; }

        //public static implicit operator HostingListingResource(HostingListing v)
        //{
        //    throw new NotImplementedException();
        //}
    }
}
