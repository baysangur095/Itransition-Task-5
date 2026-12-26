namespace TASK_5.DTO_s.USER_DTO
{
    public class UpdateBlockStatusDto
    {
        public List<int> UserIds { get; set; } = new();
        public bool IsBlocked { get; set; }
    }
}