using Google.Apis.Auth.OAuth2;
using Google.Apis.Auth.OAuth2.Flows;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Gmail.v1;
using Google.Apis.Services;
using MimeKit;
using Microsoft.AspNetCore.WebUtilities;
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
            var clientSecrets = new ClientSecrets
            {
                ClientId = _configuration["Gmail:ClientId"],
                ClientSecret = _configuration["Gmail:ClientSecret"]
            };

            var token = new TokenResponse
            {
                RefreshToken = _configuration["Gmail:RefreshToken"]
            };

            using var flow = new GoogleAuthorizationCodeFlow(
                new GoogleAuthorizationCodeFlow.Initializer
                {
                    ClientSecrets = clientSecrets,
                    Scopes = new[] { GmailService.Scope.GmailSend }
                });

            var credential = new UserCredential(flow, "user", token);

            await credential.RefreshTokenAsync(cancellationToken);

            using var gmailService = new GmailService(
                new BaseClientService.Initializer
                {
                    HttpClientInitializer = credential,
                    ApplicationName = "Itransition-Task-5"
                });

            var message = new MimeMessage();

            message.From.Add(new MailboxAddress(
                "User Management",
                _configuration["Gmail:Email"]!));

            message.To.Add(MailboxAddress.Parse(email));

            message.Subject = "Confirm your email";

            message.Body = new TextPart("html")
            {
                Text = $"""
                    <h2>Welcome!</h2>
                    <p>Please confirm your email address.</p>
                    <a href="{System.Net.WebUtility.HtmlEncode(link)}">
                        Confirm email
                    </a>
                    <p>This link expires in 24 hours.</p>
                    """
            };

            using var stream = new MemoryStream();

            await message.WriteToAsync(stream, cancellationToken);

            var gmailMessage = new Google.Apis.Gmail.v1.Data.Message
            {
                Raw = WebEncoders.Base64UrlEncode(stream.ToArray())
            };

            await gmailService.Users.Messages
                .Send(gmailMessage, "me")
                .ExecuteAsync(cancellationToken);
        }

        
    }
}