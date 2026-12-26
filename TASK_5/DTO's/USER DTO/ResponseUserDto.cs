namespace TASK_5.DTO_s.USER_DTO
{
    public class UserResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime? LastLoginAt { get; set; }
        public bool IsVerified { get; set; }
        public bool IsBlocked { get; set; }
    }
}