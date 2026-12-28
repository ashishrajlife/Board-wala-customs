using System.ComponentModel.DataAnnotations;

namespace ValousWorld.Web.Models.Entities
{
    public class HomeBanner
{
    public int Id { get; set; }
    public string Position { get; set; } = "Hero";
    public string MediaType { get; set; } = "image";
    public string DesktopImage { get; set; } = string.Empty;
    public string? Title { get; set; }
    public string? Subtitle { get; set; }
    public string? ButtonText { get; set; }
    public string? LinkUrl { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
}
}