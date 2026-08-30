using AutoMapper;
using Hosting_System.Core.Models;
using Hosting_System.Core.Repositories;
using Hosting_System.Core.Resources.HostingSystem.Core.Resources;
using Hosting_System.Core.Services;
using HostingSystem.Core.Enums;
using HostingSystem.Core.Models;
using HostingSystem.Core.Repositories;

namespace Hosting_System.Service.Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly IHostingListingRepository _listingRepository;
        private readonly IMapper _mapper;
        private readonly IEmailService _emailService;


        public BookingService(IBookingRepository bookingRepository,
                              IHostingListingRepository listingRepository,
                              IMapper mapper, IEmailService emailService)
        {
            _bookingRepository = bookingRepository;
            _listingRepository = listingRepository;
            _mapper = mapper;
            _emailService = emailService;
        }

        public async Task<BookingResource> CreateBookingAsync(BookingResource resource)
        {

            var listing = await _listingRepository.GetByIdAsync(resource.ListingId);
            if (listing == null)
                throw new KeyNotFoundException("Listing not found.");

            var booking = _mapper.Map<Booking>(resource);
            booking.Status = BookingStatus.Pending;
            booking.HostingList = listing;
            booking.HostingList.Status = Status.InProcess;
            await _listingRepository.UpdateAsync(booking.HostingList);


            var createdBooking = await _bookingRepository.AddAsync(booking);
            await _bookingRepository.SaveAsync();
            try
            {
                Console.WriteLine("--- מתחיל ניסיון שליחת מייל ---");
               
               
                await _emailService.SendEmailAsync(
                    listing.User.FirstName,
                    listing.User.Email,
                    "הזמנה חדשה",
                    $"נוספה הזמנה חדשה לאירוח שלך על ידי {booking.Initiator.FirstName} {booking.Initiator.LastName}. ההזמנה מחכה לאישור."   
                );
                Console.WriteLine("--- המייל נשלח בהצלחה לפי הקוד ---");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"שליחת מייל נכשלה: {ex.Message}");
            }
            return _mapper.Map<BookingResource>(createdBooking);
        }

        public async Task UpdateStatusAsync(BookingResource resource)
        {
            var booking = await _bookingRepository.GetByIdAsync((int)resource.Id);
            if (booking == null)
                throw new Exception("Booking not found");
            var massage = "";
            booking.Status = resource.Status;
            if(booking.Status != BookingStatus.Pending)
            {
                if (booking.Status == BookingStatus.Approved)
                {
                    massage = "ההזמנה אושרה";
                    var otherBookings = await _bookingRepository.GetByListingIdAsync(booking.ListingId);

                    foreach (var b in otherBookings.Where(b => b.Id != resource.Id && b.Status == BookingStatus.Pending))
                    {
                        b.Status = BookingStatus.Declined;
                        b.HostingList.Status = Status.Open;
                    }

                    booking.HostingList.Status = Status.Closed;
                }
                else
                {
                    if (booking.Status == BookingStatus.Declined)
                    {
                        massage = "ההזמנה נדחתה";
                        booking.HostingList.Status = Status.Open;
                    }
                }
                await _bookingRepository.SaveAsync();
                try
                {
                    await _emailService.SendEmailAsync(
                        booking.Initiator.FirstName,
                        booking.Initiator.Email,
                        "סטטוס הזמנה עודכן",
                        massage
                    );
                }
                catch (Exception ex)
                {
                    Console.WriteLine("--- שגיאה בשליחת מייל: " + ex.Message + " ---");
                    Console.WriteLine($"שגיאה בשליחת מייל: {ex.Message}");
                }
            }
        }

        public async Task<IEnumerable<BookingResource>> GetBookingsAsInitiatorAsync(int userId, BookingStatus? status = null)
        {
            var bookings = await _bookingRepository.GetBookingsAsInitiatorAsync(userId, status);
            return _mapper.Map<IEnumerable<BookingResource>>(bookings);
        }

        public async Task<IEnumerable<BookingResource>> GetBookingsAsOwnerAsync(int userId, BookingStatus? status = null)
        {
            var bookings = await _bookingRepository.GetBookingsAsOwnerAsync(userId, status);
            return _mapper.Map<IEnumerable<BookingResource>>(bookings);
        }

        public async Task DeleteAsync(int bookingId)
        {
            var booking = await _bookingRepository.GetByIdAsync(bookingId);

            if (booking == null)
                throw new KeyNotFoundException("Booking not found.");
            await _bookingRepository.DeleteAsync(booking);
            await _bookingRepository.SaveAsync();
        }

    }
}
