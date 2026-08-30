using Hosting_System.Core.Models;
using Hosting_System.Core.Repositories;
using HostingSystem.Core.Enums;
using HostingSystem.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hosting_System.Data.DateRepository
{
    public class BookingRepository : IBookingRepository
    {
        private readonly Context _context;

        public BookingRepository(Context context)
        {
            _context = context;
        }

        public async Task<Booking> AddAsync(Booking booking)
        {
            _context.bookings.Add(booking);
            await _context.SaveChangesAsync();

            return await _context.bookings
                .Include(b => b.HostingList)
                    .ThenInclude(h => h.User)
                .Include(b => b.Initiator)
                .FirstOrDefaultAsync(b => b.Id == booking.Id);
        }

        public async Task<Booking?> GetByIdAsync(int id)
        {
            return await _context.bookings
                .Include(b => b.HostingList)
                    .ThenInclude(h => h.User)
                .Include(b => b.Initiator)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<IEnumerable<Booking>> GetBookingsAsInitiatorAsync(int userId, BookingStatus? status = null)
        {
            var query = _context.bookings
                .AsNoTracking()
                .Include(b => b.HostingList).ThenInclude(h => h.User)
                .Include(b => b.Initiator)
                .Where(b => b.InitiatorId == userId);

            if (status.HasValue)
            {
                query = query.Where(b => b.Status == status.Value);
            }

            return await query.ToListAsync();
        }

        public async Task<IEnumerable<Booking>> GetBookingsAsOwnerAsync(int userId, BookingStatus? status = null)
        {
            var query = _context.bookings
                .AsNoTracking()
                .Include(b => b.HostingList).ThenInclude(h => h.User)
                .Include(b => b.Initiator)
                .Where(b => b.HostingList.UserId == userId);

            if (status.HasValue)
            {
                query = query.Where(b => b.Status == status.Value);
            }

            return await query.ToListAsync();
        }

        public async Task<IEnumerable<Booking>> GetByListingIdAsync(int listingId)
        {
            return await _context.bookings
                .Include(b => b.HostingList)
                    .ThenInclude(h => h.User)
                .Include(b => b.Initiator)
                .Where(b => b.ListingId == listingId)
                .ToListAsync();
        }

        public async Task UpdateAsync(Booking booking)
        {
            _context.bookings.Update(booking);
        }

        public async Task DeleteAsync(Booking booking)
        {
            _context.bookings.Remove(booking);
        }
        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
