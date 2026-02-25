using System.ComponentModel;

namespace Blog.Models
{
    public class AdminBind
    {

        public Guid Id { get; set; }

        public string username { get; set; }

        public string? Email { get; set; }

        public string password { get; set; }
        [DefaultValue("")]
        public string? message { get; set; }
    }
}
