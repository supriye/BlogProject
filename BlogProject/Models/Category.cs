namespace BlogProject.Models
{
    public class Categories
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public ICollection<PostCategory> PostCategories { get; set; }
    }
}
