using Hosting_System.Core.Repositories;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;
using System;
using System.Threading.Tasks;
using SmtpClient = MailKit.Net.Smtp.SmtpClient;
using Microsoft.Extensions.Configuration;

namespace Hosting_System.Data.DateRepository
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendEmailAsync(string recipientName, string recipientEmail, string subject, string body)
        {
            try
            {
                string smtpServer = _config["EmailSettings:SmtpServer"];
                int port = int.Parse(_config["EmailSettings:SmtpPort"] ?? "587");
                string user = _config["EmailSettings:SmtpUser"];
                string pass = _config["EmailSettings:SmtpPass"];

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("Hosting Community", user));
                message.To.Add(new MailboxAddress(recipientName, recipientEmail));
                message.Subject = subject;
                message.Body = new TextPart("plain")
                {
                    Text = body
                };

                using (var client = new SmtpClient())
                {
                    client.ServerCertificateValidationCallback = (s, c, h, e) => true;

                    await client.ConnectAsync(smtpServer, port, SecureSocketOptions.StartTls);

                    await client.AuthenticateAsync(user, pass);

                    await client.SendAsync(message);

                    await client.DisconnectAsync(true);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending email to {recipientEmail}: {ex.Message}");
                throw;
            }
        }
    }
}