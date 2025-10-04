using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace BlogProject.Models
{
    public class Posts
    {
        public int Id { get; set; }

        [Required] // Title should not be empty
        public string Title { get; set; }

        [Required] // Content should not be empty
        public string Content { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [BindNever]
        public string UserId { get; set; }

        [BindNever]
        public User User { get; set; }

        [BindNever]
        public ICollection<Comment> Comments { get; set; }

        [BindNever]
        public ICollection<PostCategory> PostCategories { get; set; } = new List<PostCategory>();

        [BindNever]
        public ICollection<PostTag> PostTags { get; set; } = new List<PostTag>();
    }
}
