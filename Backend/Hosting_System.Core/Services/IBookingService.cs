using Hosting_System.Core.Resources.HostingSystem.Core.Resources;
using HostingSystem.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hosting_System.Core.Services
{
    public interface IBookingService
    {
        Task<BookingResource> CreateBookingAsync(BookingResource resource);
        Task UpdateStatusAsync(BookingResource resource);
        Task<IEnumerable<BookingResource>> GetBookingsAsInitiatorAsync(int userId, BookingStatus? status = null);

        Task<IEnumerable<BookingResource>> GetBookingsAsOwnerAsync(int userId, BookingStatus? status = null);
        Task DeleteAsync(int id);
    }
}
