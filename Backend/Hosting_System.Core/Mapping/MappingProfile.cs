using AutoMapper;
using Hosting_System.Core.Models;
using Hosting_System.Core.Resources.HostingSystem.Core.Resources;
using HostingSystem.Core.Models;
using HostingSystem.Core.Resources;
using NetTopologySuite.Geometries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HostingSystem.Core.Mapping
{
    public class MappingProfile: Profile
    {
        public MappingProfile()
        {
            CreateMap<User, UserResource>().ReverseMap();

            CreateMap<HostingListing, HostingListingResource>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Name,
                opt => opt.MapFrom(src => $"{src.User.FirstName} {src.User.LastName}"))
                .ForMember(dest => dest.Telephone,
                opt => opt.MapFrom(src => src.User.Telephone))
                .ForMember(dest => dest.Email,
                opt => opt.MapFrom(src => src.User.Email))
                .ForMember(dest => dest.Longitude,
                opt => opt.MapFrom(src => src.Location.X))
                .ForMember(dest => dest.Latitude,
                opt => opt.MapFrom(src => src.Location.Y));


            CreateMap<HostingListingResource, HostingListing>()
                .ForMember(dest => dest.Location, opt => opt.MapFrom(src =>
                new GeometryFactory(new PrecisionModel(), 4326)
                .CreatePoint(new Coordinate(src.Longitude, src.Latitude))));

        
            CreateMap<Booking, BookingResource>()
                .ForMember(dest => dest.FullAddress, opt => opt.MapFrom(src => src.HostingList.FullAddress))
                .ForMember(dest => dest.InitiatorName,
                    opt => opt.MapFrom(src => $"{src.Initiator.FirstName} {src.Initiator.LastName}"))
                .ForMember(dest => dest.Listing,
                    opt => opt.MapFrom(src => src.HostingList.Listing))
                .ForMember(dest => dest.date,
                    opt => opt.MapFrom(src => src.HostingList.Date))
                .ForMember(dest => dest.ReceiverName,
                     opt => opt.MapFrom(src =>$"{src.HostingList.User.FirstName} {src.HostingList.User.LastName}"));
            CreateMap<BookingResource, Booking>();
           
        }
        
    }
}
