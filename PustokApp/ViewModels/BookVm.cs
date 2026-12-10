using PustokApp.Models;

namespace PustokApp.ViewModels;

public class BookVm
{
    public Book Book { get; set; } = null!;
    public List<Book> Books { get; set; } = null!;
    public List<Tag> Tags { get; set; } = null!;
    public List<Author> Authors { get; set; } = null!;
    public List<BookImage> BookImages { get; set; } = null!;
    public List<BookTag> BookTags { get; set; } = null!;

    public List<Book> RelatedBooks { get; set; } = null!;
}
