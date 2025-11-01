namespace K8sManager.Models;

public class AppImage
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public bool RequiresDomain { get; set; }
    public bool RequiresDatabase { get; set; }
}
