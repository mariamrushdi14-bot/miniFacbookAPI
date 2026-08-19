namespace miniFacebook.Models
{
    public class Comments
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime createAt { get; set; }
        public int userId {  get; set; }
        public Users User { get; set; }
        public int postId {  get; set; }
        public Posts Post { get; set; }
    }
}
