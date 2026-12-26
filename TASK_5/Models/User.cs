namespace TASK_5.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public DateTime? LastLoginAt { get; set; }
        public bool IsVerified { get; set; }
        public bool IsBlocked { get; set; }

    }
}
