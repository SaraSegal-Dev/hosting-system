using Hosting_System.Core.Resources.HostingSystem.Core.Resources;
using Hosting_System.Core.Services;
using HostingSystem.Core.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Hosting_System.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public BookingController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpPost]
        public async Task<ActionResult<BookingResource>> CreateBooking(BookingResource resource)
        {
            var result = await _bookingService.CreateBookingAsync(resource);
            return Ok(result);
        }

        [HttpPut("status")]
        public async Task<IActionResult> UpdateStatus(BookingResource resource)
        {
            await _bookingService.UpdateStatusAsync(resource);
            return NoContent();
        }

        [HttpGet("initiator/{userId}")]
        public async Task<ActionResult<IEnumerable<BookingResource>>> GetBookingsAsInitiator(int userId, [FromQuery] BookingStatus? status)
        {   
            var bookings = await _bookingService.GetBookingsAsInitiatorAsync(userId, status);
            return Ok(bookings);
        }

        [HttpGet("owner/{userId}")]
        public async Task<ActionResult<IEnumerable<BookingResource>>> GetBookingsAsOwner(int userId, [FromQuery] BookingStatus? status)
        {
            var bookings = await _bookingService.GetBookingsAsOwnerAsync(userId, status);
            return Ok(bookings);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBooking(int id)
        {
            await _bookingService.DeleteAsync(id);
            return NoContent();
        }
    }
}
