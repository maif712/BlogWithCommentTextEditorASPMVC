using System.Diagnostics;
using System.Threading.Tasks;
using BlogWithCommentTextEditorASPMVC.Data;
using BlogWithCommentTextEditorASPMVC.Models;
using BlogWithCommentTextEditorASPMVC.Models.Dtos.Blog;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlogWithCommentTextEditorASPMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var posts = await _context.BlogPosts
                    .OrderByDescending(bp => bp.CreatedAt)
                    .Select(bp => new IndexBlogPostViewModel
                    {
                        Id = bp.Id,
                        Title = bp.Title,
                        ImageThumbnail = bp.ImageThumbnail,
                        CreatedAt = bp.CreatedAt,
                        AuthorName = bp.AppUser != null ? bp.AppUser.UserName : "Unknown"
                    })
                    .AsNoTracking()
                    .ToListAsync();


                return View(posts);

            }
            catch (Exception)
            {

                throw;
            }
        }

        public IActionResult Privacy()
        {
            return View();
        }

    }
}
