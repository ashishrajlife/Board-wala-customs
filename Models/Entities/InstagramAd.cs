namespace ValousWorld.Web.Models.Entities;

public class InstagramAd
{
    public int Id { get; set; }
    public string Url { get; set; } = string.Empty;   // original instagram link
    public string Type { get; set; } = "post";         // "reel" or "post"
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public string? MediaUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}