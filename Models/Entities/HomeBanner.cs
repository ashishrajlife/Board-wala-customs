using System.ComponentModel.DataAnnotations;

namespace ValousWorld.Web.Models.Entities
{
    public class HomeBanner
    {
        public int HomeBannerId { get; set; }

        [Required]
        [MaxLength(20)]
        public string Placement { get; set; } = "Hero";

        [Required]
        [MaxLength(300)]
        public string DesktopImage { get; set; } = string.Empty;

        [MaxLength(300)]
        public string? MobileImage { get; set; }

        [MaxLength(100)]
        public string? Subtitle { get; set; }

        [MaxLength(120)]
        public string? Title { get; set; }

        [MaxLength(40)]
        public string? ButtonText { get; set; }

        [MaxLength(300)]
        public string? LinkUrl { get; set; }

        public int SortOrder { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [MaxLength(10)]
        public string MediaType { get; set; } = "image";   // "image" | "video"

        public int? CategoryId { get; set; }
    }
}