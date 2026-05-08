namespace MyTaskFlowAPI.DTOs.Tasks
{
    public class UserDTO
    {
        public Guid Id { get; set; }
        public string? Email { get; set; }
        public string? FullName { get; set; }
        public int GlobalRole { get; set; }
        public string? Role { get; set; } // "System Admin" or "User"
        public DateTime CreateAt { get; set; }
        public bool IsActive { get; set; }
    }
}