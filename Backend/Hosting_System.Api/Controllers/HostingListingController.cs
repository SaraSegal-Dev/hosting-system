using HostingSystem.Core.Enums;
using HostingSystem.Core.Models;
using HostingSystem.Core.Resources;
using HostingSystem.Core.Services;
using HostingSystem.Service;
using Microsoft.AspNetCore.Mvc;
using NetTopologySuite.Geometries;

namespace Hosting_System.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class HostingListingController : ControllerBase
    {
        private readonly IHostingListingService _listingService;

        public HostingListingController(IHostingListingService listingService)
        {
            _listingService = listingService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var listings = await _listingService.GetAllAsync();

            return Ok(listings);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var listing = await _listingService.GetByIdAsync(id);
            return Ok(listing);
        }
        [HttpPost]
        public async Task<IActionResult> CreateListing(HostingListingResource resource)
        { 
            var result = await _listingService.AddAsync(resource);
             return Ok(result);
         }

        [HttpDelete("{id}")]
        public async Task DeleteListing(int id)
        {
            await _listingService.DeleteAsync(id);
        }

        [HttpGet("user/{id}")]
        public async Task<IActionResult> GetByUserId(int id)
        {
            var listings = await _listingService.GetByUserIdAsync(id);
            return Ok(listings);
        }
        [HttpGet("cities")]
        public async Task<IActionResult> getCities(int? id)
        {
            var listings = await _listingService.getCities(id);
            return Ok(listings);
        }
        [HttpGet("search")]
        public async Task<IActionResult> Search(ListingType? type, DateTime? date, Sector? sector, GuestType? guestType, int? NumOfGuests, double? longitude, double? latitude, double? distanceInKm, string?city, int? userId)
        {
            var results = await _listingService.SearchAsync(type, date, sector, guestType, NumOfGuests, longitude, latitude, distanceInKm,city, userId);
            return Ok(results);
        }

        [HttpPut]
        public async Task Update(HostingListingResource obj)
        {
            await _listingService.UpdateAsync(obj);
        }

    }
}