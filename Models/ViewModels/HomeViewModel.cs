using ValousWorld.Web.Models.Entities;

namespace ValousWorld.Web.Models.ViewModels
{
    public class HomeViewModel
    {
        public List<HomeBanner> Banners { get; set; } = new();
        public List<HomeSectionVm> Sections { get; set; } = new();
    }

    public class HomeSectionVm
    {
        public HomeSection Section { get; set; } = null!;
        public List<Product> Products { get; set; } = new();
    }
}