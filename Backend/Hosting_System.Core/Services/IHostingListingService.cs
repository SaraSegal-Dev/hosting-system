using  HostingSystem.Core.Enums;
using HostingSystem.Core.Models;
using HostingSystem.Core.Resources;
using NetTopologySuite.Geometries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace HostingSystem.Core.Services
{
    public interface IHostingListingService
    {
        Task<IEnumerable<HostingListingResource>> GetAllAsync();
        Task<HostingListingResource?> GetByIdAsync(int id);
        Task<HostingListingResource> AddAsync(HostingListingResource obj);
        Task UpdateAsync(HostingListingResource obj);
        Task DeleteAsync(int id);
        Task<IEnumerable<HostingListingResource>> GetByUserIdAsync(int id);
        Task<IEnumerable<HostingListingResource>> SearchAsync(ListingType? type,DateTime? date, Sector? sector, GuestType? guestType, int? NumOfGuests, double? longitude, double? latitude, double? distanceInKm, string? city, int? userId);
        Task<IEnumerable<string>> getCities(int? id);
    }
}
