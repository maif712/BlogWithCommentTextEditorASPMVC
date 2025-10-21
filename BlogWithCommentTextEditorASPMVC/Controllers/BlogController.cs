using BlogWithCommentTextEditorASPMVC.Data;
using BlogWithCommentTextEditorASPMVC.Models.Dtos.Blog;
using BlogWithCommentTextEditorASPMVC.Models.Dtos.Comment;
using BlogWithCommentTextEditorASPMVC.Models.Entities.Comment;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BlogWithCommentTextEditorASPMVC.Controllers
{
    public class BlogController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BlogController(ApplicationDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public async Task<IActionResult> Search(string? q)
        {
            try
            {
                // Send the user back to the home page if no query provided
                if (string.IsNullOrWhiteSpace(q))
                {
                    return RedirectToAction("Index", "Home");
                }

                var query = _context.BlogPosts.AsQueryable();

                if (!string.IsNullOrWhiteSpace(q))
                {
                    query = query.Where(bp => bp.Title.Contains(q) || bp.Content.Contains(q));
                }

                var results = await query
                    .OrderByDescending(bp => bp.CreatedAt)
                    .Select(bp => new SearchBlogPostViewModel
                    {
                        Id = bp.Id,
                        Title = bp.Title,
                        ImageThumbnail = bp.ImageThumbnail,
                        CreatedAt = bp.CreatedAt,
                        AuthorName = bp.AppUser != null ? bp.AppUser.UserName : "Unknown"
                    })
                    .AsNoTracking()
                    .ToListAsync();

                return View(results);
            }
            catch (Exception)
            {

                throw;
            }
        }


        [HttpGet]
        public async Task<IActionResult> Details(Guid id)
        {
            try
            {
                var post = await _context.BlogPosts
                    .AsNoTracking()
                    .Where(bp => bp.Id == id)
                    .Select(bp => new SingleBlogPostDto()
                    {
                        Id = bp.Id,
                        Title = bp.Title,
                        Content = bp.Content,
                        CreatedAt = bp.CreatedAt,
                        AuthorName = bp.AppUser != null ? bp.AppUser.UserName : "Unknown",
                        CommentDetailsDto = bp.Comments
                        .OrderByDescending(c => c.CreatedAt)
                        .Select(c => new CommentDetailsDto()
                        {
                            Text = c.Text,
                            AuthorName = c.AuthorName,
                            CreatedAt = c.CreatedAt
                        }).ToList()

                    }).FirstOrDefaultAsync();

                if(post == null)
                {
                    return NotFound();
                }

                BlogPostDetailsViewModel viewModel = new BlogPostDetailsViewModel()
                {
                    SingleBlogPostDto = post
                };

                return View(viewModel);
            }
            catch (Exception)
            {

                throw;
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> AddComment(CreateCommentDto createCommentDto)
        {
            if (!ModelState.IsValid)
            {
                return RedirectToAction("Details", new { id = createCommentDto.BlogPostId });
            };
            
            try
            {
                CommentEntity newComment = new()
                {
                    Id = Guid.CreateVersion7(),
                    Text = createCommentDto.Text,
                    AuthorName = createCommentDto.AuthorName,
                    AppUserId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value),
                    BlogPostId = createCommentDto.BlogPostId,
                    CreatedAt = DateTime.UtcNow
                };

                await _context.Comments.AddAsync(newComment);
                await _context.SaveChangesAsync();
                return RedirectToAction("Details" , new { id = createCommentDto.BlogPostId });
            }
            catch (Exception)
            {

                throw;
            }
        }
        
    }
}
