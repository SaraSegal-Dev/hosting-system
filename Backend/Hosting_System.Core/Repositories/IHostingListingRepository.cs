using  HostingSystem.Core.Enums;
using HostingSystem.Core.Models;
using NetTopologySuite.Geometries;
using NetTopologySuite.Geometries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace HostingSystem.Core.Repositories
{
    public interface IHostingListingRepository
    {
        Task<IEnumerable<HostingListing>> GetAllAsync();
        Task<HostingListing> AddAsync(HostingListing obj);
        Task UpdateAsync(HostingListing obj);
        Task DeleteAsync(HostingListing obj);
        Task<HostingListing> GetByIdAsync(int id);
        Task<IEnumerable<HostingListing>> GetByUserIdAsync(int id);
        Task<IEnumerable<HostingListing>> SearchAsync(ListingType? type, DateTime? date, Sector? sector, GuestType? guestType, int? NumOfGuests, Point? p, double? distanceInKm, string? city,int? userId);
        Task<IEnumerable<string>> getCities(int? id);
        Task SaveAsync();
    }
}
