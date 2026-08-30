using HostingSystem.Data;
using HostingSystem.Core.Enums;
using HostingSystem.Core.Models;
using HostingSystem.Core.Repositories;
using HostingSystem.Core.Services;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices.JavaScript;
using System.Text;
using System.Threading.Tasks;

namespace HostingSystem.Data.DateRepository
{
    public class HostingListingRepository : IHostingListingRepository
    {
        private readonly Context _context;

        public HostingListingRepository(Context context)
        {
            _context = context;
        }

     
        public async Task<HostingListing> AddAsync(HostingListing obj)
{
            _context.hostingListings.Add(obj);

            return await _context.hostingListings
                .Include(h => h.User)
                .FirstOrDefaultAsync(h => h.Id == obj.Id);
        }

        public async Task DeleteAsync(HostingListing obj)
        {
                _context.hostingListings.Remove(obj);
        }

        public async Task<IEnumerable<HostingListing>> GetAllAsync()
        {
            return await _context.hostingListings
                .AsNoTracking()
                .Where(o => o.Status != Status.Closed && o.Date >= DateTime.Today)
                .Include(l => l.User)
                .ToListAsync();
        }

        public async Task<HostingListing?> GetByIdAsync(int id)
        {
            return await _context.hostingListings
                .Include(l => l.User)
                .FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task<IEnumerable<HostingListing>> GetByUserIdAsync(int id)
        {
            return await _context.hostingListings
                .AsNoTracking()
                .Include(h => h.User) 
                .Where(h => h.UserId == id)
                .ToListAsync();
        }

        public async Task<IEnumerable<string>> getCities(int? id)
        {
            if (id == null)
            {
                return await _context.hostingListings
                .Where(o => o.Status != Status.Closed && o.Date >= DateTime.Today)
                .Select(l => l.City)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();
            }
            else
            {
                return await _context.hostingListings
                .Where(o => o.UserId == id)
                .Select(l => l.City)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();
            }
        }

        public async Task<IEnumerable<HostingListing>> SearchAsync(ListingType? type, DateTime? date, Sector? sector, GuestType? guestType, int? NumOfGuests, Point? p,double? distanceInKm,string? city,int? userId)
        {

            var query = _context.hostingListings
                .AsNoTracking()
                .Include(o => o.User)
               .Where(o => (o.Status != Status.Closed && o.Date >= DateTime.Today) || (userId != null))
                .AsQueryable();

            if (type.HasValue)
            {
                query = query.Where(o => o.Listing == type.Value);
            }
            if (date.HasValue)
            {
                query = query.Where(o => o.Date.Date == date.Value.Date);
            }

            if (sector.HasValue)
            {
                query = query.Where(o => o.HostingSector == (Sector)sector.Value);
            }

            if (guestType.HasValue)
            {
                query = query.Where(o => o.TargetType == (GuestType)guestType.Value);
            } 

            if (p != null)
            {
                double radiusInMeters = (distanceInKm ?? 10) / 111.0;


                query = query.Where(o => o.Location.Distance(p) <= radiusInMeters);
            }

            if (NumOfGuests.HasValue)
            {
                query = query.Where(o => o.GuestCount == (NumOfGuests));
            }
            if (city!=null)
            {               
                query = query.Where(o => o.City.ToLower() == city.ToLower());
            }
            if (userId.HasValue)
            {
                query = query.Where(o => o.UserId == userId);
            }
            foreach (var item in query)
            {
                Console.WriteLine($"Found item {item.Id} with status {item.Status}");
            }
            return await query.ToListAsync();
        
        }

        public async Task UpdateAsync(HostingListing obj)
        {
            _context.hostingListings.Update(obj);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }

    }
}
