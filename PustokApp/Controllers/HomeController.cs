using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PustokApp.Data;
using PustokApp.Models;
using PustokApp.ViewModels;
using System.Diagnostics;

namespace PustokApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly PustokDbContext _context;
        public HomeController(PustokDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            HomeVm homeVm = new HomeVm
            {
                Sliders = _context.Sliders.ToList(),

                FeaturedBooks = _context.Books.Include(x => x.Author)
                .Include(x => x.BookImages)
                .Where(x => x.IsFeatured).ToList(),

                NewArrivalBooks = _context.Books.Include(x => x.Author)
                .Include(x => x.BookImages)
                .Where(x => x.IsNew).ToList(),

                DiscountedBooks = _context.Books.Include(x => x.Author)
                .Include(x => x.BookImages)
                .Where(x => x.DiscountPercent > 0).ToList()
            };
            return View(homeVm);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
