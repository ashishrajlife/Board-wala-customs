using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ValousWorld.Web.Models.Entities
{
    [Table("HomeSections")]
    public class HomeSection
    {
        [Key]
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
        public string SourceType { get; set; } = "NewArrivals"; // NewArrivals | Featured | Category

        public int? CategoryId { get; set; }

        public int ItemCount { get; set; } = 10; // clamped 2..24 in controller

        public int SortOrder { get; set; } = 0;

        public bool IsActive { get; set; } = true;
    }
}