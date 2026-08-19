namespace miniFacebook.Models
{
    public class Posts
    {
        public int Id { get; set; }
        public string Content { get; set; }
        public DateTime CreatedDate { get; set; }
        public int userId { get; set; }
        public Users User { get; set; }
        public ICollection<Comments> Comments { get; set; }
    }
}
