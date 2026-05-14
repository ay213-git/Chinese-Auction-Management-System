
////using Microsoft.Extensions.Configuration;
////using Microsoft.Extensions.Logging;
////using System.Net;
///////using System.Net;
////using System.Net.Mail;
////using System.Threading.Tasks;

////namespace Server.BLL
////{
////    // Interface שמגדיר את הממשק לשליחת מיילים
////    public interface IEmailService
////    {
////        Task SendEmailAsync(string toEmail, string subject, string body);
////    }

////    // מחלקת השירות שמיישמת את IEmailService
////    public class EmailService : IEmailService
////    {
////        // שדות פרטיים ששואבים את הערכים מקובץ ההגדרות
////        private readonly string _smtpServer;
////        private readonly int _smtpPort;
////        private readonly string _smtpUser;
////        private readonly string _smtpPassword;
////        private readonly ILogger<EmailService> _logger;

////        // קונסטרוקטור המקבל את ההגדרות מתוך קובץ appsettings.json
////        public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
////        {
////            _logger = logger;

////            // אתחול השדות מתוך ה-configuration
////            _smtpServer = configuration["Email:SmtpServer"] ?? throw new ArgumentNullException("SMTP server is not configured.");
////            _smtpPort = int.TryParse(configuration["Email:SmtpPort"], out int port) ? port : 587; // ברירת מחדל 587 אם לא נמצא
////            _smtpUser = configuration["Email:SmtpUser"] ?? throw new ArgumentNullException("SMTP user is not configured.");
////            _smtpPassword = configuration["Email:SmtpPassword"] ?? throw new ArgumentNullException("SMTP password is not configured.");


////        }

////        // פונקציה לשליחת מייל אסינכרונית
////        public async Task SendEmailAsync(string toEmail, string subject, string body)
////        {
////            try
////            {
////                // יצירת אובייקט של SMTP Client
////                var smtpClient = new SmtpClient(_smtpServer)
////                {
////                    Port = _smtpPort,
////                    Credentials = new NetworkCredential(_smtpUser, _smtpPassword),
////                    EnableSsl = true,
////                };

////                // יצירת הודעת מייל
////                var mailMessage = new MailMessage
////                {
////                    From = new MailAddress(_smtpUser),
////                    Subject = subject,
////                    Body = body,
////                    IsBodyHtml = true, // במקרה של שליחת HTML
////                };

////                // הוספת כתובת היעד
////                mailMessage.To.Add(toEmail);

////                // שליחת המייל
////                await smtpClient.SendMailAsync(mailMessage);

////                // לוג על הצלחה
////                _logger.LogInformation($"Email sent successfully to {toEmail} with subject '{subject}'");
////            }
////            catch (Exception ex)
////            {
////                // טיפול בשגיאה במקרה של כישלון
////                _logger.LogError($"Failed to send email to {toEmail}. Error: {ex.Message}");
////                throw new Exception($"Error sending email to {toEmail}.", ex);
////            }
////        }
////    }
////}
//using Microsoft.Extensions.Configuration;
//using Microsoft.Extensions.Logging;
//using System.Net;
//using System.Net.Mail;
//using System.Threading.Tasks;

//namespace Server.BLL
//{
//    // Interface שמגדיר את הממשק לשליחת מיילים
//    public interface IEmailService
//    {
//        Task SendEmailAsync(string toEmail, string subject, string body);
//    }

//    // מחלקת השירות שמיישמת את IEmailService
//    public class EmailService : IEmailService
//    {
//        private readonly string _smtpServer;
//        private readonly int _smtpPort;
//        private readonly string _smtpUser;
//        private readonly string _smtpPassword;
//        private readonly ILogger<EmailService> _logger;

//        // קונסטרוקטור שמקבל את ההגדרות מתוך קובץ appsettings.json
//        public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
//        {
//            _logger = logger;

//            _smtpServer = configuration["Email:SmtpServer"]
//                          ?? throw new ArgumentNullException("SMTP server is not configured.");

//            _smtpPort = int.TryParse(configuration["Email:SmtpPort"], out int port) ? port : 587;

//            _smtpUser = configuration["Email:SmtpUser"]
//                        ?? throw new ArgumentNullException("SMTP user is not configured.");

//            _smtpPassword = configuration["Email:SmtpPassword"]
//                            ?? throw new ArgumentNullException("SMTP password is not configured.");
//        }

//        // פונקציה לשליחת מייל אסינכרונית
//        public async Task SendEmailAsync(string toEmail, string subject, string body)
//        {
//            try
//            {
//                using var smtpClient = new SmtpClient(_smtpServer)
//                {
//                    Port = _smtpPort,
//                    Credentials = new NetworkCredential(_smtpUser, _smtpPassword),
//                    EnableSsl = true,
//                    DeliveryMethod = SmtpDeliveryMethod.Network,
//                    UseDefaultCredentials = false
//                };

//                using var mailMessage = new MailMessage
//                {
//                    From = new MailAddress(_smtpUser),
//                    Subject = subject,
//                    Body = body,
//                    IsBodyHtml = true
//                };

//                mailMessage.To.Add(toEmail);

//                // שליחה
//                await smtpClient.SendMailAsync(mailMessage);

//                _logger.LogInformation($"Email sent successfully to {toEmail} with subject '{subject}'");
//            }
//            catch (SmtpException smtpEx)
//            {
//                _logger.LogError($"SMTP error sending email to {toEmail}: {smtpEx.Message}");
//                throw new CustomException($"SMTP error sending email to {toEmail}.", smtpEx);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError($"Unexpected error sending email to {toEmail}: {ex.Message}");
//                throw new CustomException($"Unexpected error sending email to {toEmail}.", ex);
//            }
//        }
//    }

//    // חריגה מותאמת לשירות מיילים
//    public class CustomException : Exception
//    {
//        public CustomException(string message, Exception? inner = null) : base(message, inner) { }
//    }
//}

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace Server.BLL
{
    // Interface שמגדיר את הממשק לשליחת מיילים
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string subject, string body);
    }

    // מחלקת השירות שמיישמת את IEmailService
    public class EmailService : IEmailService
    {
        private readonly string _smtpServer;
        private readonly int _smtpPort;
        private readonly string _smtpUser;
        private readonly string _smtpPassword;
        private readonly ILogger<EmailService> _logger;

        // קונסטרוקטור שמקבל את ההגדרות מתוך appsettings.json
        public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
        {
            _logger = logger;

            _smtpServer = configuration["Email:SmtpServer"]
                ?? throw new ArgumentNullException("SMTP server is not configured.");

            _smtpPort = int.TryParse(configuration["Email:SmtpPort"], out int port)
                ? port
                : 587;

            _smtpUser = configuration["Email:SmtpUser"]
                ?? throw new ArgumentNullException("SMTP user is not configured.");

            _smtpPassword = configuration["Email:SmtpPassword"]
                ?? throw new ArgumentNullException("SMTP password is not configured.");
        }

        // שליחת מייל אסינכרונית
        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            _logger.LogInformation(
                "📧 Sending email | To: {Email} | Subject: {Subject}",
                toEmail,
                subject
            );

            try
            {
                using var smtpClient = new SmtpClient(_smtpServer)
                {
                    Port = _smtpPort,
                    Credentials = new NetworkCredential(_smtpUser, _smtpPassword),
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false
                };

                using var mailMessage = new MailMessage
                {
                    From = new MailAddress(_smtpUser),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };

                mailMessage.To.Add(toEmail);

                await smtpClient.SendMailAsync(mailMessage);

                _logger.LogInformation(
                    "✅ Email sent successfully | To: {Email}",
                    toEmail
                );
            }
            catch (SmtpException ex)
            {
                _logger.LogError(
                    ex,
                    "❌ SMTP error while sending email | To: {Email}",
                    toEmail
                );

                throw new CustomException(
                    "Email sending failed: SMTP configuration or connection error.",
                    ex
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "❌ Unexpected error while sending email | To: {Email}",
                    toEmail
                );

                throw new CustomException(
                    "Email sending failed due to unexpected error.",
                    ex
                );
            }
        }
    }

    // חריגה מותאמת לשירות מיילים
    public class CustomException : Exception
    {
        public CustomException(string message, Exception? inner = null)
            : base(message, inner) { }
    }
}
