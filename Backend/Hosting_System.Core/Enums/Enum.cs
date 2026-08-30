using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HostingSystem.Core.Enums
{
        public enum Sector
        {
            frum = 1,
            Hasidic = 2,
            Religious = 3,
            General = 4
        }
        public enum Status
        {
            Open = 1,
            InProcess = 2,
            Closed = 3   
        }
        public enum BookingStatus
        {
            Pending = 1,  
            Approved = 2,  
            Declined = 3   
        }
        public enum GuestType
        {
            Men = 1,
            Women = 2,
            Family = 3
        }
        public enum ListingType
        {
            Offer = 1, 
            Request = 2
        }

}
