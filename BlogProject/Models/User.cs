using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Hosting;

namespace BlogProject.Models
{
    public class User : IdentityUser
    {
        public ICollection<Posts> Posts { get; set; }
        public ICollection<Comment> Comments { get; set; }
    }
}
