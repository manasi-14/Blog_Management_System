namespace Blog.Models
{
    public class Admin
    {
        public Guid Id { get; set; }


        public string Title { get; set; }
      
        public DateOnly date { get; set; }

        public string Description { get; set; }

        public string Password { get; set; }

    }
}
