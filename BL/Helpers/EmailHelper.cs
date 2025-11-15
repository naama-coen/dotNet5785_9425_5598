using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Helpers
{
    /// <summary>
    /// Provides helper methods for sending emails using SMTP.
    /// </summary>
    public static class EmailHelper
    {
        private const string smtpHost = "smtp.gmail.com";
        private const int smtpPort = 587;
        private const string senderEmail = "yourEmail@gmail.com";
        private const string senderPassword = "yourAppPassword"; 

        public static void SendEmail(string recipientEmail, string subject, string body)
        {
            using var smtp = new SmtpClient(smtpHost, smtpPort)
            {
                Credentials = new NetworkCredential(senderEmail, senderPassword),
                EnableSsl = true
            };

            var message = new MailMessage(senderEmail, recipientEmail, subject, body);
            smtp.Send(message);
        }
    }
}
