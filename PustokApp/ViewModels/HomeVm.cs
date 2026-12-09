using PustokApp.Models;

namespace PustokApp.ViewModels;

public class HomeVm
{
    public List<Slider> Sliders { get; set; } = null!;
    public List<Book> FeaturedBooks { get; set; } = null!;
    public List<Book> NewArrivalBooks { get; set; } = null!;
    public List<Book> DiscountedBooks { get; set; } = null!;
}
