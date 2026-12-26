using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using TASK_5.Data;
using TASK_5.DTO_s.ACCOUNT_DTO;
using TASK_5.Exceptions;
using TASK_5.Models;
using Microsoft.AspNetCore.DataProtection;
using System.Security.Cryptography;


namespace TASK_5.Services
{
    public class AccountService
    {
        private readonly AppDbContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly EmailService _emailService;
        private readonly ITimeLimitedDataProtector _protector;
        private readonly IConfiguration _configuration;

        public AccountService(
            AppDbContext context,
            IPasswordHasher<User> passwordHasher,
            EmailService emailService,
            IDataProtectionProvider provider,
            IConfiguration configuration)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _emailService = emailService;
            _configuration = configuration;

            _protector = provider
                .CreateProtector("EmailConfirmation")
                .ToTimeLimitedDataProtector();
        }

        public async Task<User> RegisterAsync(RegisterDto newUser)
        {
            User user = new();
            user.Name = newUser.Name;
            user.Email = newUser.Email;
            user.PasswordHash = _passwordHasher.HashPassword(user, newUser.Password);
            _context.Users.Add(user);
            
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is PostgresException pgEx
                && pgEx.SqlState == PostgresErrorCodes.UniqueViolation
                && pgEx.ConstraintName == "IX_Users_Email")
            {
                throw new EmailAlreadyExistsException();
            }
            string token = _protector.Protect(
                user.Id.ToString(),
                TimeSpan.FromHours(24));

            string appUrl = _configuration["AppUrl"]!.TrimEnd('/');

            string link = $"{appUrl}/Account/ConfirmEmail?token={Uri.EscapeDataString(token)}";

            _emailService.QueueEmail(user.Email, link);

            return user;

            
        }

        public async Task<User?> LoginAsync(LoginDto dto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null || user.IsBlocked)
            {
                return null;
            }

            var result = _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                dto.Password);

            if (result == PasswordVerificationResult.Failed)
            {
                return null;
            }

            user.LastLoginAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return user;
        }

        public async Task<bool> ConfirmEmailAsync(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                return false;
            }

            try
            {
                string value = _protector.Unprotect(token);

                if (!int.TryParse(value, out int userId))
                {
                    return false;
                }

                var user = await _context.Users.FindAsync(userId);

                if (user == null)
                {
                    return false;
                }

                user.IsVerified = true;

                await _context.SaveChangesAsync();

                return true;
            }
            catch (CryptographicException)
            {
                return false;
            }
        }

    }
}
