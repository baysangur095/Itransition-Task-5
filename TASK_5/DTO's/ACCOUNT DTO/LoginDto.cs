using System.ComponentModel.DataAnnotations;

namespace TASK_5.DTO_s.ACCOUNT_DTO
{
    public class LoginDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [DisplayFormat(ConvertEmptyStringToNull = false)]
        [Required(AllowEmptyStrings = true)]
        [MinLength(1)]
        public string Password { get; set; } = string.Empty;
    }
}