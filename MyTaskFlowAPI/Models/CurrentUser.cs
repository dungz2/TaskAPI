public class CurrentUser
{
    public Guid Id { get; set; }
    public string Role { get; set; } = string.Empty;
    public bool IsAdmin { get; set; }
}