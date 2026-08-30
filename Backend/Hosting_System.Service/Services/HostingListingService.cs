namespace HostingSystem.Service;

using AutoMapper;
using Hosting_System.Core.Models;
using Hosting_System.Core.Repositories;
using HostingSystem.Core.Enums;
using HostingSystem.Core.Models;
using HostingSystem.Core.Repositories;
using HostingSystem.Core.Resources;
using HostingSystem.Core.Services;
using NetTopologySuite.Geometries;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class HostingListingService : IHostingListingService
{
    private readonly IHostingListingRepository _hostingListingRepository;
    private readonly IBookingRepository _bookingRepository;
    private readonly IMapper _mapper;

    public HostingListingService(IHostingListingRepository hostingListingRepository, IBookingRepository bookingRepository, IMapper mapper)
    {
        _hostingListingRepository= hostingListingRepository;
        _bookingRepository = bookingRepository;
        _mapper = mapper;
    }

    public async Task<HostingListingResource> AddAsync(HostingListingResource hostingListing)
    {
        var hostingListingEntity = _mapper.Map<HostingListing>(hostingListing);

        hostingListingEntity.Status = Status.Open;

        var returnedHostingListing = await _hostingListingRepository.AddAsync(hostingListingEntity);

        await _hostingListingRepository.SaveAsync();

        return _mapper.Map<HostingListingResource>(returnedHostingListing);
    }

    public async Task DeleteAsync(int id)
    {
        HostingListing hl= await _hostingListingRepository.GetByIdAsync(id);
        if (hl == null)
            throw new KeyNotFoundException("hosting listing not found");
        if(hl.Status==Status.InProcess)
        {
            var otherBookings = await _bookingRepository.GetByListingIdAsync(hl.Id);

            foreach (var b in otherBookings.Where(b => b.Id != hl.Id && b.Status == BookingStatus.Pending))
            {
                b.Status = BookingStatus.Declined;
            }         
        }
        hl.Status = Status.Closed;
        await _hostingListingRepository.SaveAsync();
    }

    public async Task<IEnumerable<HostingListingResource>> GetAllAsync()
    {
        var returnedHostingListing= await _hostingListingRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<HostingListingResource>>(returnedHostingListing);
    }

    public async Task<HostingListingResource?> GetByIdAsync(int id)
    {
        var returnedHostingListing = await _hostingListingRepository.GetByIdAsync(id);
        if (returnedHostingListing == null)
            throw new KeyNotFoundException("hosting listing not found");
        return _mapper.Map<HostingListingResource>(returnedHostingListing);
    }

    public async Task<IEnumerable<HostingListingResource>> GetByUserIdAsync(int id)
    {
        IEnumerable<HostingListing> hostingListings= await _hostingListingRepository.GetByUserIdAsync(id);
        return _mapper.Map<IEnumerable<HostingListingResource>>(hostingListings);
    }

    public async Task<IEnumerable<string>> getCities(int? id)
    {
        return await _hostingListingRepository.getCities(id);
    }

    public async Task<IEnumerable<HostingListingResource>> SearchAsync(ListingType? type, DateTime? date, Sector? sector, GuestType? guestType, int? NumOfGuests, double? longitude, double? latitude, double? distanceInKm,string? city, int? userId)
    {
        Point? p = null;

        if (longitude.HasValue && latitude.HasValue)
        {
            p = new GeometryFactory(new PrecisionModel(), 4326)
                .CreatePoint(new Coordinate(longitude.Value, latitude.Value));
        }
        IEnumerable<HostingListing> hls=await _hostingListingRepository.SearchAsync(type, date, sector, guestType, NumOfGuests, p, distanceInKm,city, userId);
        return _mapper.Map<IEnumerable<HostingListingResource>>(hls);
    }

    public async Task UpdateAsync(HostingListingResource obj)
    {
        if (obj == null || !obj.Id.HasValue)
            throw new ArgumentException("Invalid listing data or missing ID.");
        HostingListing hl=await _hostingListingRepository.GetByIdAsync(obj.Id.Value);
        if (hl == null) throw new KeyNotFoundException("hostingListings dosn't exist");
        _mapper.Map(obj, hl);
        await _hostingListingRepository.UpdateAsync(hl);
        await _hostingListingRepository.SaveAsync();
    }

    
}
