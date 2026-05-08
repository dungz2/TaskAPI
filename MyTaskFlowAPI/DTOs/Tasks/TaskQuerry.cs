public class TaskQuery
{
    public Guid? WorkspaceId { get; set; }
    public int? Status { get; set; }
    public Guid? AssigneeId { get; set; }

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}