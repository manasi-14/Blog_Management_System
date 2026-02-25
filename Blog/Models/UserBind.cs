namespace Blog.Models
{
    public class UserBind
    {

        public Guid Id { get; set; }

        public string username { get; set; }

        public string password { get; set; }
        public string? message { get; set; } = string.Empty;
    }
}
