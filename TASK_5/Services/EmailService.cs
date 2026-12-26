using System.Net;
using System.Net.Mail;
using System.Threading.Channels;

namespace TASK_5.Services
{
    public class EmailService : BackgroundService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;

        private readonly Channel<(string Email, string Link)> _queue =
            Channel.CreateUnbounded<(string Email, string Link)>();

        public EmailService(
            IConfiguration configuration,
            ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public void QueueEmail(string email, string link)
        {
            _queue.Writer.TryWrite((email, link));
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            await foreach (var item in
                _queue.Reader.ReadAllAsync(stoppingToken))
            {
                try
                {
                    await SendEmailAsync(
                        item.Email, item.Link, stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Email sending failed.");
                }
            }
        }

        private async Task SendEmailAsync(
            string email,
            string link,
            CancellationToken cancellationToken)
        {
            string sender = _configuration["EmailSettings:Email"]!;
            string password = _configuration["EmailSettings:Password"]!;

            using var smtp = new SmtpClient("smtp.gmail.com", 587)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(sender, password)
            };

            using var message = new MailMessage
            {
                From = new MailAddress(sender, "User Management"),
                Subject = "Confirm your email",
                Body = $"""
                    <h2>Welcome!</h2>
                    <p>Please confirm your email address.</p>
                    <a href="{WebUtility.HtmlEncode(link)}">
                        Confirm email
                    </a>
                    <p>This link expires in 24 hours.</p>
                    """,
                IsBodyHtml = true
            };

            message.To.Add(email);

            await smtp.SendMailAsync(message, cancellationToken);
        }
    }
}