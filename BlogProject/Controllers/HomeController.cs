using BlogProject.Data;
using BlogProject.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<User> _userManager;

    public HomeController(ApplicationDbContext context, UserManager<User> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index(int page = 1)
    {
        int pageSize = 5; // show 5 posts per page

        var userId = _userManager.GetUserId(User);

        // if not logged in → show empty list
        if (userId == null)
        {
            return View(new List<Posts>());
        }

        // base query with related data (User, Categories, Tags)
        IQueryable<Posts> query = _context.Posts
            .Include(p => p.User)
            .Include(p => p.PostCategories)
                .ThenInclude(pc => pc.Category)
            .Include(p => p.PostTags)
                .ThenInclude(pt => pt.Tag);


        // if user is not admin → filter by logged-in user
        if (!User.IsInRole("Admin"))
        {
            query = query.Where(p => p.UserId == userId);
        }

        query = query.OrderByDescending(p => p.CreatedAt);

        // total count (for pagination)
        var totalPosts = await query.CountAsync();

        // fetch only current page records
        var posts = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        // pass pagination data to view
        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = (int)Math.Ceiling(totalPosts / (double)pageSize);

        return View(posts);
    }
}
