using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ValousWorld.Web.Models.Entities
{
    [Table("HomeBanners")]
    public class HomeBanner
    {
        [Key]
        public int HomeBannerId { get; set; }

        [Required]
        [MaxLength(20)]
        public string Placement { get; set; } = "Hero"; // Hero | Tiles | Banner2 | Banner3

        [Required]
        [MaxLength(300)]
        public string DesktopImage { get; set; } = string.Empty;

        [MaxLength(300)]
        public string? MobileImage { get; set; }

        [MaxLength(100)]
        public string? Subtitle { get; set; }

        [MaxLength(120)]
        public string? Title { get; set; }
        [MaxLength(10)]
        public string MediaType { get; set; } = "image"; // "image" or "video"
         public int? CategoryId { get; set; }

        [MaxLength(40)]
        public string? ButtonText { get; set; }

        [MaxLength(300)]
        public string? LinkUrl { get; set; }

        public int SortOrder { get; set; } = 0;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}