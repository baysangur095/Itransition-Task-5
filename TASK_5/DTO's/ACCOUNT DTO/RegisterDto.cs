using System.ComponentModel.DataAnnotations;

namespace TASK_5.DTO_s.ACCOUNT_DTO
{

    public class RegisterDto
    {
        [Required]
        [StringLength(50)]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
    }
}
