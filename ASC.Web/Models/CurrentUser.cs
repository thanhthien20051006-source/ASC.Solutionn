namespace ASC.Web.Models;

public class CurrentUser
{
    public string? UserId { get; set; }
    public string? UserName { get; set; }
    public string? Email { get; set; }
    public IList<string> Roles { get; set; } = new List<string>();
    public bool IsAuthenticated { get; set; }
}
