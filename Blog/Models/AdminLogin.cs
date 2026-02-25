using Azure.Identity;
using System.ComponentModel;

namespace Blog.Models
{
    public class AdminLogin
    {
        public Guid Id { get; set; }

        public string username { get; set; }

        public  string? Email { get; set; }

        public string password { get; set; }
        public string? message { get; set; } = string.Empty;
    }
}
