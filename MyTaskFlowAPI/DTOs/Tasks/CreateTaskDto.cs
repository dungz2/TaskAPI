public class CreateTaskDto
{
    public string? TITTLE { get; set; }
    public string? _DESCRIPTION { get; set; }
    public int _PRIORITY { get; set; }
    public DateTime? DUEDATE { get; set; }
    public Guid WORKSPACEID { get; set; }
}