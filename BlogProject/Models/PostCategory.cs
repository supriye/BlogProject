namespace BlogProject.Models
{
    public class PostCategory
    {
        public int PostId { get; set; }
        public Posts Post { get; set; }

        public int CategoryId { get; set; }
        public Categories Category { get; set; }
    }
}
