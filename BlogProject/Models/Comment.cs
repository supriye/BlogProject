namespace BlogProject.Models
{
    public class Comment
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int PostId { get; set; }
        public Posts Post { get; set; }

        public string UserId { get; set; }
        public User User { get; set; }
    }
}
