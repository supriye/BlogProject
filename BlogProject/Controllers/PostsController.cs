using BlogProject.Data;
using BlogProject.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlogProject.Controllers
{
    public class PostsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<User> _userManager;

        public PostsController(ApplicationDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Posts
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Index(string search, int page = 1, int pageSize = 5)
        {
            var query = _context.Posts
                .Include(p => p.User)
                .Include(p => p.PostCategories).ThenInclude(pc => pc.Category)
                .Include(p => p.PostTags).ThenInclude(pt => pt.Tag)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(p =>
                    p.Title.Contains(search) ||
                    p.Content.Contains(search) ||
                    p.PostCategories.Any(pc => pc.Category.Name.Contains(search)) ||
                    p.PostTags.Any(pt => pt.Tag.Name.Contains(search))
                );
            }

            var posts = await query
                .OrderByDescending(p => p.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return View(posts);
        }

        // GET: Posts/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var post = await _context.Posts
                .Include(p => p.User)
                .Include(p => p.Comments).ThenInclude(c => c.User)
                .Include(p => p.PostCategories).ThenInclude(pc => pc.Category)
                .Include(p => p.PostTags).ThenInclude(pt => pt.Tag)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (post == null) return NotFound();
            return View(post);
        }

        // GET: Posts/Create
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = await _context.Categories.ToListAsync();
            ViewBag.Tags = await _context.Tags.ToListAsync();
            return View();
        }

        // POST: Posts/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Create(Posts post, int[] selectedCategories, int[] selectedTags)
        {
            post.UserId = _userManager.GetUserId(User);
            ModelState.Remove("UserId");
            ModelState.Remove("User");
            ModelState.Remove("Comments");
            ModelState.Remove("PostCategories");
            ModelState.Remove("PostTags");

            if (ModelState.IsValid)
            {
                // Add selected categories
                post.PostCategories = selectedCategories.Select(cId => new PostCategory
                {
                    Post = post,
                    CategoryId = cId
                }).ToList();

                // Add selected tags
                post.PostTags = selectedTags.Select(tId => new PostTag
                {
                    Post = post,
                    TagId = tId
                }).ToList();

                _context.Add(post);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categories = await _context.Categories.ToListAsync();
            ViewBag.Tags = await _context.Tags.ToListAsync();
            return View(post);
        }

        // GET: Posts/Edit/5
        [Authorize]
        public async Task<IActionResult> Edit(int id)
        {
            var post = await _context.Posts
                .Include(p => p.PostCategories)
                .Include(p => p.PostTags)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (post == null) return NotFound();

            if (post.UserId != _userManager.GetUserId(User) && !User.IsInRole("Admin"))
                return Forbid();

            ViewBag.Categories = await _context.Categories.ToListAsync();
            ViewBag.Tags = await _context.Tags.ToListAsync();
            return View(post);
        }

        // POST: Posts/Edit/5
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Edit(int id, Posts post, int[] selectedCategories, int[] selectedTags)
        {
            if (id != post.Id) return NotFound();

            ModelState.Remove("UserId");
            ModelState.Remove("User");
            ModelState.Remove("Comments");
            ModelState.Remove("PostCategories");
            ModelState.Remove("PostTags");

            if (ModelState.IsValid)
            {
                var dbPost = await _context.Posts
                    .Include(p => p.PostCategories)
                    .Include(p => p.PostTags)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (dbPost == null) return NotFound();

                if (dbPost.UserId != _userManager.GetUserId(User) && !User.IsInRole("Admin"))
                    return Forbid();

                dbPost.Title = post.Title;
                dbPost.Content = post.Content;

                // Update categories
                dbPost.PostCategories.Clear();
                foreach (var cId in selectedCategories)
                {
                    dbPost.PostCategories.Add(new PostCategory { PostId = dbPost.Id, CategoryId = cId });
                }

                // Update tags
                dbPost.PostTags.Clear();
                foreach (var tId in selectedTags)
                {
                    dbPost.PostTags.Add(new PostTag { PostId = dbPost.Id, TagId = tId });
                }

                _context.Update(dbPost);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categories = await _context.Categories.ToListAsync();
            ViewBag.Tags = await _context.Tags.ToListAsync();
            return View(post);
        }

        // GET: Posts/Delete/5
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var post = await _context.Posts.FindAsync(id);
            if (post == null) return NotFound();

            if (post.UserId != _userManager.GetUserId(User) && !User.IsInRole("Admin"))
                return Forbid();

            return View(post);
        }

        // POST: Posts/Delete/5
        [HttpPost, ActionName("Delete")]
        [Authorize]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var post = await _context.Posts
                .Include(p => p.PostCategories)
                .Include(p => p.PostTags)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (post != null)
            {
                if (post.UserId != _userManager.GetUserId(User) && !User.IsInRole("Admin"))
                    return Forbid();

                _context.Posts.Remove(post);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
