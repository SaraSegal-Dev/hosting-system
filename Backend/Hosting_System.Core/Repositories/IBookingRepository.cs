using Hosting_System.Core.Models;
using HostingSystem.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hosting_System.Core.Repositories
{
    public interface IBookingRepository
    {
        Task<Booking> AddAsync(Booking booking);
        Task<Booking?> GetByIdAsync(int id);
        Task<IEnumerable<Booking>> GetBookingsAsInitiatorAsync(int userId, BookingStatus? status = null);

        Task<IEnumerable<Booking>> GetBookingsAsOwnerAsync(int userId, BookingStatus? status = null);
        Task UpdateAsync(Booking booking);
        Task DeleteAsync(Booking booking);
        Task<IEnumerable<Booking>> GetByListingIdAsync(int listingId);
        Task SaveAsync();
    }
}
