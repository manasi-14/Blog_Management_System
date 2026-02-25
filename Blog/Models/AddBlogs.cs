namespace Blog.Models
{
    public class AddBlogs
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;

        public DateTime Date { get; set; }

        public string Description { get; set; } = string.Empty;

    }
}
