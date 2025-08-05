using Logistic_Services.Context;
using Logistic_Services.DTOs;
using Logistic_Services.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mysqlx.Crud;
using System.Diagnostics;

namespace Logistic_Services.Controllers
{
    public class HomeController : Controller
    {
        private readonly LogisticServicesDbContext dbContext;

        public HomeController(LogisticServicesDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public  async Task<IActionResult> Index()
        {
            //Fetch Count User
            //Fetch Count Services
            //Fetch Count OrderCompleted
            var dashboard = new DashboardCounterDTO();
            dashboard.UserCount =  await dbContext.Users.Where(x=>x.IsDeleted == false).CountAsync();
            dashboard.ServiceCount = await dbContext.Services.Where(x => x.IsDeleted == false).CountAsync();
            dashboard.OrderCompleted = await dbContext.Orders.Where(x => x.IsDeleted == false
            && x.IsComplete == true).CountAsync();
            //Testimonials
            var testimoials = await (from user in dbContext.Users
                               join comment in dbContext.Testimoials
                               on user.Id equals comment.CustomerId
                               where user.IsDeleted == false && user.UserType == "Customer"
                               && (comment.IsDeleted == false )
                               orderby comment.CreationDate descending
                               select new UserTestimonailDTO
                               {
                                   Id = comment.Id,
                                   Comment = comment.Comment,
                                   Title = comment.Title,
                                   Image = user.Image == null ? "https://img.freepik.com/free-vector/blue-circle-with-white-user_78370-4707.jpg" : user.Image,
                                   Date = comment.CreationDate.ToShortDateString(),
                                   IsDeleted = comment.IsDeleted,
                                   UserEmail = user.Email,
                                   UserName = user.FirstName + " " + user.LastName

                               }).ToListAsync();
            return View(Tuple.Create<DashboardCounterDTO, List<UserTestimonailDTO>>(dashboard,testimoials));
        }
        public  async Task<IActionResult> AboutUs()
        {
            //Get All Teams
            var teames = await (from user in dbContext.Users
                                where user.UserType == "Employee" && user.IsDeleted == false
                                orderby user.CreationDate ascending
                                select new EmployeeTeamDTO
                                {
                                    Id = user.Id,
                                    Image = user.Image == null ? "https://img.freepik.com/free-vector/blue-circle-with-white-user_78370-4707.jpg":user.Image,
                                    Name = user.FirstName + " "+ user.LastName,
                                    ServiceName = user.ServiceName == null ? "Not Specified" : user.ServiceName,
                                }).ToListAsync();
            return View(teames);
        }
        public  async Task<IActionResult> Services()
        {
            //Services In Site With Button To Access Login 
            var services = await (from service in dbContext.Services
                                  join category in dbContext.Categories
                                  on service.CategoryId equals category.Id
                                  where service.IsDeleted == false  
                                  orderby service.CreationDate ascending
                                  select new ServiceDTO
                                  {
                                      Id = service.Id,
                                      Name = service.Name,
                                      Description = service.Description,
                                      Category =category.Name,
                                      Image = service.Image == null? "https://img.pikbest.com/png-images/service-logo-design-template-vector-element_1756087.png!sw800" : service.Image,
                                      Price = service.Price,    
                                      Unit = service.Unit,
                                      Time = $"Since {service.CreationDate.ToShortTimeString()}"
                                  }).ToListAsync();

            return View(services);
        }
        public async Task<IActionResult> Error()
        {
            ViewBag.ErrorTitle = "";
            ViewBag.Time = DateTime.Now.ToShortDateString();
            return View();
        }
        public  async Task<IActionResult> Login()
        {
            return View();
        }
        public  async Task<IActionResult> Register()
        {
            return View();
        }
        [HttpPost]
        public  async Task<IActionResult> Login(string email,string password)
        {
            var user  = await dbContext.Users.FirstOrDefaultAsync(x => x.Email == email
            && x.Password == password && x.IsDeleted == false);
            if (user == null)
            {
                
                var query = await dbContext.Users.FirstOrDefaultAsync(x => x.Email == email);
                if (query != null)
                {
                    if (query.IsDeleted)
                        ViewBag.ErrorTitle = "Your Account Has Been Suspend";
                       
                    else
                        ViewBag.ErrorTitle = "Wrong User Name Or Password";
                }
                else
                {
                    ViewBag.ErrorTitle = "User Not Found";
                }
                ViewBag.ReturnController = "Login";
                ViewBag.ReturnAction = "Home";
                ViewBag.Time = DateTime.Now.ToShortDateString();
                return View("Error");
            }
            else
            {
                HttpContext.Session.SetInt32("Id", user.Id);
                HttpContext.Session.SetString("Type",user.UserType);
                var query = await dbContext.Orders.FirstOrDefaultAsync(x => x.CustomerId == user.Id
                && x.IsDeleted == false && x.IsComplete == false && x.IsCheckedOut == false);
                if(query != null)
                {
                    HttpContext.Session.SetInt32("OrderId", query.Id);
                }
                else
                {
                    Models.Order order = new Models.Order()
                    {
                        CustomerId = user.Id,
                        IsApproved = false,
                        Address = "",
                        City = "",
                        Region = "",
                        CompletDate = null,
                        CreationDate =DateTime.Now, 
                        IsComplete = false,
                        IsDeleted = false,
                        IsPaid = false,
                        Note = "",
                        PaymentMethodId = null,
                        ServiceDate = null,
                        Title = $"New Order For {user.FirstName } - {user.LastName}",
                        TotalPrice = 0,
                        UpdateDate = null,
                        IsCheckedOut = false,
                    };
                    await dbContext.Orders.AddAsync(order);
                    await dbContext.SaveChangesAsync();
                    if (order.Id > 0)
                        HttpContext.Session.SetInt32("OrderId", order.Id);
                    else
                    {
                        ViewBag.ReturnController = "Login";
                        ViewBag.ReturnAction = "Home";
                        ViewBag.Time = DateTime.Now.ToShortDateString();
                        ViewBag.ErrorTitle = "Failed To Create Order";
                        ViewBag.Time = DateTime.Now.ToShortDateString();
                        return RedirectToAction("Error");

                    }
                }
                if (user.UserType == "Admin")
                {
                    return RedirectToAction("Index", "Admin");
                }
                else
                {
                    return RedirectToAction("Index", "Customer");
                }

            }
        }
        [HttpPost]
        public  async Task<IActionResult> Register(string firstname , string lastname,
            string email,string password,string nationality,string phone,string countrycode)
        {
            User cutomer = new User()
            {
                FirstName = firstname,
                LastName = lastname,
                Email = email,
                Password = password,
                Nationality = nationality,
                CountryCode = countrycode,
                CreationDate = DateTime.Now,
                UpdateDate = null,
                Image = null,
                Phone = phone,
                ServiceName = null,
                UserType= "Customer", 
                IsDeleted = false,
            };
            await dbContext.Users.AddAsync(cutomer);
            await dbContext.SaveChangesAsync();
            if (cutomer.Id > 0)
            return RedirectToAction("Login", "Home");
            else
            {
                ViewBag.ReturnController = "Register";
                ViewBag.ReturnAction = "Home";
                ViewBag.Time = DateTime.Now.ToShortDateString();
                ViewBag.ErrorTitle = "Failed To Register New Customer";
                ViewBag.Time = DateTime.Now.ToShortDateString();
                return RedirectToAction("Error");
            }
        }
    }
}
