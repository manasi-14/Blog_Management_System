using Blog.Data;
using Blog.Models;
using Microsoft.AspNetCore.Mvc;

namespace Blog.Controllers
{
    public class BlogController : Controller
    {
        private readonly AppDbContext _appDbContext;
          public BlogController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        public IActionResult Index()
        {
            return View();
        }

        //admin part
        public IActionResult Blog()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AfterLog(AdminBind a)
        {
            // var adm=_appDbContext.adminLogins.Find(a);
            var adm = new AdminLogin();
           // if (adm  !=null)
            {
                adm.username=a.username;
                adm.Email = a.Email;
                adm.password=a.password;
                _appDbContext.adminLogins.Add(adm);
                _appDbContext.SaveChanges();
               // return View("Dashboard");
            }
            return View("Dashboard",_appDbContext.addBlogs.ToList());
        }
       
        [HttpGet,HttpPost]
        public IActionResult SignIn()
        {
            return View();
        }
        
        public IActionResult AdminAuth(AdminBind a)
        {
            
            var data = _appDbContext.adminLogins.Where(x=>x.username == a.username && x.password == a.password).ToList();
            if (data.Count > 0)
            {
                return View("Dashboard", _appDbContext.addBlogs.ToList());
            }
            else
            {
                AdminLogin admin = new AdminLogin();
                admin.message = "Invalid user login !!!";
                return View("Blog",admin);
            }
        }
        [HttpGet, HttpPost]
        public IActionResult welcome()
        {
            return View();
        }
        //user part
        [HttpGet ,HttpPost]
          public IActionResult Ulogin()
        {
            return View();
        }

        [HttpGet]
        public IActionResult UsignIn()
        {
            return View();
        }

       
        public IActionResult UAuth(UserBind u)
        {
            var usr =new UserLogin();
            
              usr.username=u.username;
                usr.password=u.password;
           
            _appDbContext.userLogins.Add(usr);
            _appDbContext.SaveChanges();
            return View("Ulogin");
        }
        
        public IActionResult Ulogin2(UserLogin u)
        {
            var usr = _appDbContext.userLogins.FirstOrDefault(x=>x.username==u.username && x.password==u.password);
            
            if (usr !=null){
               
                usr.username = u.username;
                usr.password = u.password;
                //_appDbContext.userLogins.Add(usr);
              
                _appDbContext.SaveChanges();
                var MyBlogs = _appDbContext.addBlogs.ToList();

                return View("wel",MyBlogs);
            }
            else
            {
                UserLogin user = new UserLogin();
                user.message = "Invalid user login !!!";
               
                //if (usr.password == null)
                //{
                //    ViewBag.Error = "invalid password";
                //}
                return View("Ulogin", user);
            }
        }

        public IActionResult wel()
        {
           // var MyBlogs = _appDbContext.addBlogs.ToList();
            return View("wel");
        }

        //admin managment 

        public IActionResult AddBlogs() {
            return View();
        }
        [HttpPost]
        public IActionResult SaveBlogs(AddBlogs addBlogs) { 
            var blogs =new AddBlogs();
            {
                blogs.Title = addBlogs.Title;
                blogs.Date = addBlogs.Date;
                blogs.Description = addBlogs.Description;
                _appDbContext.addBlogs.Add(blogs);
                _appDbContext.SaveChanges();
                
            }
            var MyBlogs = _appDbContext.addBlogs.ToList();
            return View("DashBoard", MyBlogs);
        }
        public IActionResult DashBoard()
        {
            var MyBlogs = _appDbContext.addBlogs.ToList();
            return View(MyBlogs);
        }
        
        public IActionResult BlogDel(Guid id)
        {
            var blg = _appDbContext.addBlogs.FirstOrDefault(x=>x.Id==id);
            var model = _appDbContext.addBlogs.ToList();
            if (blg == null)
            {
                ViewBag.Message = "Data not found !!!";
                return View("DashBoard", model);
            }
            else
            {
                _appDbContext.addBlogs.Remove(blg);
                _appDbContext.SaveChanges();
                ViewBag.Message = "Data deleted successfully";
                return View("DashBoard",model);
            }
                
        }
        public IActionResult BlogEdit(Guid id)
        {
            var blg =_appDbContext.addBlogs.FirstOrDefault(x=>x.Id==id);
            if(blg == null)
            {
                return NotFound();
            }
            else
            {
                return View(blg);
            }
        }
        public IActionResult Edit(AddBlogs addBlogs)
        {
            if (ModelState.IsValid) {
                _appDbContext.addBlogs.Update(addBlogs);
                _appDbContext.SaveChanges();
                return RedirectToAction("DashBoard");
            }
            return View(BlogEdit);
        }
    }
}
