namespace K8sManager.Models;

public class Deployment
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string AppName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Domain { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
