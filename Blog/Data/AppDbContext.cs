using Blog.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Blog.Data;

    public class AppDbContext:DbContext

    {
        public AppDbContext(DbContextOptions <AppDbContext> options) : base(options)
        {

        }
  // public  DbSet<Admin> Admins { get; set; }
    //public DbSet<User> Users { get; set; }

    public DbSet<AdminLogin> adminLogins { get; set; }

    public DbSet<UserLogin> userLogins { get; set; }
    public DbSet<AddBlogs> addBlogs { get; set; }

   // public DbSet<Admin> admins { get; set; }
    }

