using System.ComponentModel.DataAnnotations;

namespace ValousWorld.Web.Models.Entities
{
    public class HomeSection
    {
        public int HomeSectionId { get; set; }

        [Required]
        [MaxLength(80)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(160)]
        public string? Subtitle { get; set; }

        [MaxLength(40)]
        public string? ButtonText { get; set; }

        [MaxLength(300)]
        public string? ButtonLink { get; set; }

        [Required]
        [MaxLength(20)]
        public string SourceType { get; set; } = "NewArrivals";   // NewArrivals | Featured | Category

        public int? CategoryId { get; set; }

        public int ItemCount { get; set; } = 10;

        public int SortOrder { get; set; }

        public bool IsActive { get; set; } = true;
    }
}