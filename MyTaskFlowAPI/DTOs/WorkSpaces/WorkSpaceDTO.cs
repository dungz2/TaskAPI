namespace MyTaskFlowAPI.DTOs.WorkSpaces
{
    public class WorkSpaceDTO
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public Guid OwnerId { get; set; }
        public string? OwnerName { get; set; }
        public DateTime CreateAt { get; set; }
        public int MemberCount { get; set; }
    }
}