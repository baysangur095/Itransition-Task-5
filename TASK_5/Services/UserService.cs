using Microsoft.EntityFrameworkCore;
using TASK_5.Data;
using TASK_5.DTO_s.USER_DTO;

namespace TASK_5.Services
{
    public class UserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<UserResponseDto>> GetUsersAsync()
        {
            return await _context.Users
                .AsNoTracking()
                .OrderByDescending(u => u.LastLoginAt.HasValue)
                .ThenByDescending(u => u.LastLoginAt)
                .ThenBy(u => u.Id)
                .Select(u => new UserResponseDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    Email = u.Email,
                    LastLoginAt = u.LastLoginAt,
                    IsVerified = u.IsVerified,
                    IsBlocked = u.IsBlocked
                })
                .ToListAsync();
        }

        public async Task<int> UpdateBlockStatusAsync(
            UpdateBlockStatusDto dto)
        {
            return await _context.Users
                .Where(u => dto.UserIds.Contains(u.Id))
                .ExecuteUpdateAsync(s => s.SetProperty(
                    u => u.IsBlocked, dto.IsBlocked));
        }

        public async Task<int> DeleteAsync(SelectedUsersDto dto)
        {
            return await _context.Users
                .Where(u => dto.UserIds.Contains(u.Id))
                .ExecuteDeleteAsync();
        }

        public async Task<int> DeleteUnverifiedAsync()
        {
            return await _context.Users
                .Where(u => !u.IsVerified)
                .ExecuteDeleteAsync();
        }
    }
}