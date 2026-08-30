using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hosting_System.Core.Repositories
{
    public interface IEmailService
    {
        Task SendEmailAsync(string recipientName, string recipientEmail, string subject, string body);
    }
}
