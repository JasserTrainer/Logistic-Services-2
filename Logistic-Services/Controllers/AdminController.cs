using Logistic_Services.Context;
using Logistic_Services.DTOs;
using Logistic_Services.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mysqlx.Crud;
using System.Xml.Linq;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static System.Net.Mime.MediaTypeNames;

namespace Logistic_Services.Controllers
{
    public class AdminController : Controller
    {
        private readonly LogisticServicesDbContext dbContext;
        private readonly IWebHostEnvironment webHostEnvironment;
        public AdminController(LogisticServicesDbContext _dbContext, IWebHostEnvironment webHostEnvironment)
        {
            dbContext = _dbContext;
            this.webHostEnvironment = webHostEnvironment;
        }
        public async Task<IActionResult> Index()
        {
            var dashboard = new DashboardCounterDTO();
            dashboard.UserCount = await dbContext.Users.Where(x => x.IsDeleted == false
            && x.UserType == "Customer").CountAsync();
            dashboard.ServiceCount = await dbContext.Services.Where(x => x.IsDeleted == false).CountAsync();
            dashboard.OrderCompleted = await dbContext.Orders.Where(x => x.IsDeleted == false
            && x.IsComplete == true).CountAsync();
            dashboard.EmployeeCount = await dbContext.Users.Where(x => x.IsDeleted == false
            && x.UserType == "Employee").CountAsync();
            dashboard.ProvidedServiceCount = await dbContext.OrderServiceEmployees.Where(x => x.IsDeleted == false).CountAsync();
            dashboard.CategoriesCount = await dbContext.Categories.Where(x => x.IsDeleted == false).CountAsync();
            dashboard.Testimonails = await dbContext.Testimoials.CountAsync();
            return View(dashboard);
        }
        public async Task<IActionResult> Employee()
        {
            //Get All Teams
            var teames = await (from user in dbContext.Users
                                where user.UserType == "Employee" && user.IsDeleted == false
                                orderby user.CreationDate ascending
                                select new SystemUserDTO
                                {
                                    Id = user.Id,
                                    Image = user.Image == null ? "https://img.freepik.com/free-vector/blue-circle-with-white-user_78370-4707.jpg" : "" + user.Image,
                                    Name = user.FirstName + " " + user.LastName,
                                    ServiceName = user.ServiceName == null ? "Not Specified" : user.ServiceName,
                                    Email = user.Email,
                                    JoinDate = user.CreationDate.ToShortDateString(),
                                    Nationality = user.Nationality,
                                    Phone = user.CountryCode + "-" + user.Phone
                                }).ToListAsync();
            return View(teames);
        }
        public async Task<IActionResult> Users()
        {
            //Get All Teams
            var customers = await (from user in dbContext.Users
                                   where user.UserType == "Customer" && user.IsDeleted == false
                                   orderby user.CreationDate ascending
                                   select new SystemUserDTO
                                   {
                                       Id = user.Id,
                                       Image = user.Image == null ? "https://img.freepik.com/free-vector/blue-circle-with-white-user_78370-4707.jpg" : user.Image,
                                       Name = user.FirstName + " " + user.LastName,
                                       ServiceName = user.ServiceName == null ? "Not Specified" : user.ServiceName,
                                       Email = user.Email,
                                       JoinDate = user.CreationDate.ToShortDateString(),
                                       Nationality = user.Nationality,
                                       Phone = user.CountryCode + "-" + user.Phone
                                   }).ToListAsync();
            return View(customers);
        }
        public async Task<IActionResult> CreateEmployee()
        {
            return View(dbContext.Services.ToList());
        }
        public async Task<IActionResult> UpdateEmployee(int Id)
        {
            var query = await dbContext.Users.FirstOrDefaultAsync(x => x.Id == Id);
            if (query != null)
            {

                return View(Tuple.Create(query, dbContext.Services.ToList()));
            }
            return RedirectToAction("Employee");

        }
        [HttpPost]
        public async Task<IActionResult> CreateEmployee(string firstname, string lastname,
            string email, string password, string nationality, string phone, string countrycode,
            string serivceName)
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
                ServiceName = serivceName,
                UserType = "Employee",
                IsDeleted = false,
                
            };
            await dbContext.Users.AddAsync(cutomer);
            await dbContext.SaveChangesAsync();
            if (cutomer.Id > 0)
                return RedirectToAction("Employee");
            else
            {
                ViewBag.ErrorTitle = "Failed To Register New Employee";
                ViewBag.Time = DateTime.Now.ToShortDateString();
                ViewBag.ReturnController = "CreateEmployee"; 
                ViewBag.ReturnAction = "Admin";
                return RedirectToAction("Error");
            }
        }
        [HttpPost]
        public async Task<IActionResult> UpdateEmployee(int employeeId, string firstname, string lastname,
            string email, string password, string nationality, string phone, string countrycode
            ,bool isDeleted,string serivceName)
        {
            var employee = await dbContext.Users.FirstOrDefaultAsync(x => x.Id == employeeId);
            if (employee != null)
            {
                employee.FirstName = firstname;
                employee.LastName = lastname;
                employee.Email = email;
                employee.Password = password;
                employee.Nationality = nationality;
                employee.CountryCode = countrycode;
                employee.CreationDate = DateTime.Now;
                employee.UpdateDate = null;
                employee.Image = null;
                employee.Phone = phone;
                employee.ServiceName = serivceName;
                employee.UserType = "Employee";
                employee.IsDeleted = isDeleted;
                     dbContext.Users.Update(employee);
                await dbContext.SaveChangesAsync();
            }
            return RedirectToAction("Employee");

        }
        public async Task<IActionResult> Categories()
        {
            var categories = await (from category in dbContext.Categories
                                    select category)
                                    .ToListAsync();
            categories.ForEach(x => x.Image = "" + x.Image);
           
            return View(categories);
        }
        public async Task<IActionResult> CreateCategory()
        {
            return View();
        }
        public async Task<IActionResult> UpdateCategory(int Id)
        {
            var query = await dbContext.Categories.FirstOrDefaultAsync(x => x.Id == Id);
            if (query != null)
            {

                return View(query);
            }
            return RedirectToAction("Categories");

        }
        [HttpPost]
        public async Task<IActionResult> CreateCategory(string name, string desc, IFormFile image)
        {
            Category category = new Category()
            {
                CreationDate = DateTime.Now,
                UpdateDate = null,
                IsDeleted = false,
                Description = desc,
                Name = name,
                Image = image == null ? "" : await UploadImageAndGetURL(image)
            };
            await dbContext.AddAsync(category);
            await dbContext.SaveChangesAsync();
            return RedirectToAction("Categories");
        }
        [HttpPost]
        public async Task<IActionResult> UpdateCategory(int categoryId, string name, string desc, IFormFile image)
        {
            var category = await dbContext.Categories.FirstOrDefaultAsync(x => x.Id == categoryId);
            if (category != null)
            {
                category.Description = desc;
                category.Name = name;
                category.Image = image == null ? "" : await UploadImageAndGetURL(image);
                category.UpdateDate = DateTime.Now;
                dbContext.Update(category);
                await dbContext.SaveChangesAsync();
            }
            return RedirectToAction("Categories");

        }
        public async Task<IActionResult> Services()
        {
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
                                      Category = category.Name,
                                      Image = service.Image,
                                      Price = service.Price,
                                      Unit = service.Unit,
                                      Time = $"Since {service.CreationDate.ToShortTimeString()}"
                                  }).ToListAsync();

            return View(services);
        }
        public async Task<IActionResult> CreateService()
        {
            return View(await dbContext.Categories.Where(x=>x.IsDeleted ==  false).ToListAsync());
        }
        public async Task<IActionResult> UpdateService(int Id)
        {
            var query = await dbContext.Services.FirstOrDefaultAsync(x => x.Id == Id);
            if (query != null)
            {

                return View(Tuple.Create<Service, List<Category>>(query, await dbContext.Categories.ToListAsync()));
            }
            return RedirectToAction("Services");

        }
        [HttpPost]
        public async Task<IActionResult> CreateService(int categoryId, string desc, string name,
            float price, string unit, IFormFile image)
        {
            Service service = new Service()
            {
                CategoryId = categoryId,
                CreationDate = DateTime.Now,
                UpdateDate = null,
                IsDeleted = false,
                Description = desc,
                Name = name,
                Price = price,
                Unit = unit,
                Image = image == null ? "" : await UploadImageAndGetURL(image)
            };
            await dbContext.AddAsync(service);
            await dbContext.SaveChangesAsync();
            return RedirectToAction("Services");
        }
        [HttpPost]
        public async Task<IActionResult> UpdateService(int serviceId, int categoryId, string desc, string name,
            float price, string unit, IFormFile image)
        {
            var service = await dbContext.Services.FirstOrDefaultAsync(x => x.Id == serviceId);
            if (service != null)
            {
                service.CategoryId = categoryId;
                service.CreationDate = DateTime.Now;
                service.UpdateDate = null;
                service.IsDeleted = false;
                service.Description = desc;
                service.Name = name;
                service.Price = price;
                service.Unit = unit;
                service.Image = image == null ? "" : await UploadImageAndGetURL(image);
                dbContext.Update(service);
                await dbContext.SaveChangesAsync();

            }
            return RedirectToAction("Services");
        }

        public async Task<IActionResult> Testimonials()
        {
            //Testimonials
            var testimoials = await (from user in dbContext.Users
                                     join comment in dbContext.Testimoials
                                     on user.Id equals comment.CustomerId
                                     where user.IsDeleted == false && user.UserType == "Customer"
                                     
                                     orderby comment.CreationDate descending
                                     select new UserTestimonailDTO
                                     {
                                         Id = comment.Id,
                                         Comment = comment.Comment,
                                         Title = comment.Title,
                                         Date = comment.CreationDate.ToShortDateString(),
                                         IsDeleted = comment.IsDeleted,
                                         UserEmail = user.Email,
                                         UserName = user.FirstName + " " + user.LastName

                                     }).ToListAsync();
            return View(testimoials);
        }
        [HttpGet]
        public async Task<IActionResult> UpdateTestimonail(int Id, bool isApproved)
        {
            var query = await dbContext.Testimoials.FirstOrDefaultAsync(x => x.Id == Id);
            if (query != null)
            {
                query.IsDeleted = !isApproved;
                dbContext.Update(query);
                await dbContext.SaveChangesAsync();
            }
            return RedirectToAction("Testimonials");
        }
        public async Task<IActionResult> Orders()
        {
            var query = new List<OrderDTO>();
            var Id = HttpContext.Session.GetInt32("Id");
            if (Id != null)
            {
                query = await (from order in dbContext.Orders
                               join user in dbContext.Users
                               on order.CustomerId equals user.Id
                               where order.IsCheckedOut == true && order.IsPaid == true
                               orderby order.ServiceDate descending
                               select new OrderDTO
                               {
                                   Id = order.Id,
                                   UserName = user.FirstName + " " + user.LastName,
                                   Title = order.Title,
                                   Description = order.Note,
                                   PhoneNumber = user.Phone,
                                   CreatedDate = order.CreationDate.ToShortDateString(),
                                   CompletedDate = order.CompletDate == null ? "Not Completed Yet" : ((DateTime)order.CompletDate).ToShortDateString(),
                                   ServiceDate = order.ServiceDate == null ? ((DateTime)order.ServiceDate).ToShortDateString() : "Failed To Get",
                                   TotalPrice = order.TotalPrice == null ? 0 : (float)order.TotalPrice,
                                   Status = order.IsApproved == true ? "Approved" : order.IsApproved == false ? "Rejected":"Pending",
                                   IsApproved = order.IsApproved,
                                   IsComplete = order.IsComplete == true?true:false
                               }).ToListAsync();
            }
            return View(query);
        }
        [HttpGet]
        public async Task<IActionResult> UpdateOrder(int Id, bool isApproved)
        {
            var query = await dbContext.Orders.FirstOrDefaultAsync(x => x.Id == Id);
            if (query != null)
            {
                query.IsApproved = isApproved;
                dbContext.Update(query);
                await dbContext.SaveChangesAsync();
            }
            return RedirectToAction("Orders");
        }
        [HttpGet]
        public async Task<IActionResult> CompleteOrder(int Id)
        {
            var query = await dbContext.Orders.FirstOrDefaultAsync(x => x.Id == Id);
            if (query != null)
            {
                query.IsComplete = true;
                query.CompletDate = DateTime.Now;
                dbContext.Update(query);
                await dbContext.SaveChangesAsync();
            }
            return RedirectToAction("Orders");
        }
        public async Task<IActionResult> OrderServiceDetails(int Id)
        {
            var order = await dbContext.Orders.FirstOrDefaultAsync(x => x.Id == Id);
            var query = await (from item in dbContext.OrderServiceEmployees
                               join service in dbContext.Services on item.ServiceId equals service.Id
                               where item.IsDeleted == false && item.OrderId == Id
                               orderby item.UpdateDate descending
                               select new SelectedServiceDTO
                               {
                                   Id = item.Id,
                                   ServiceName = service.Name,
                                   Note = item.Note,
                                   Unit = item.Units.ToString(),
                                   Price = item.Units * service.Price,
                                   EmployeeName = "",
                                   IsApproved = order.IsApproved,
                                   IsComplete = order.IsComplete,
                                   LastModificationDate = item.UpdateDate == null ? item.CreationDate.ToShortTimeString()
                                   : ((DateTime)item.UpdateDate).ToShortDateString()
                               }).ToListAsync();

            return View(query);
        }
        public async Task<IActionResult> AssignEmployeeToServiceInOrder(int Id)
        {
            var orderService = await dbContext.OrderServiceEmployees.
                FirstOrDefaultAsync(x => x.Id == Id);
            if (orderService == null)
                return RedirectToAction("Orders");
            else
            {
                ViewBag.Employee = await dbContext.Users.Where(x => x.UserType == "Employee")
                    .ToListAsync();
                return View(orderService);
            }
        }
        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Remove("Id");
            HttpContext.Session.Remove("OrderId");
            HttpContext.Session.Remove("Type");
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Error()
        {
            ViewBag.ErrorTitle = "";
            ViewBag.Time = DateTime.Now.ToShortDateString();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AssignEmployeeToServiceInOrder(int orderServiceId,
            int employeeID)
        {
            var orderService = await dbContext.OrderServiceEmployees.
                FirstOrDefaultAsync(x => x.Id == orderServiceId);
            if (orderService == null)
                return RedirectToAction("Index");
            else
            {
                orderService.EmployeeId = employeeID;
                orderService.UpdateDate = DateTime.Now;
                orderService.Note = "";
                dbContext.Update(orderService);
                await dbContext.SaveChangesAsync();
                return RedirectToAction(nameof(OrderServiceDetails), new { Id = orderService.OrderId });
            }

        }

        public async Task<string> UploadImageAndGetURL(IFormFile file)
        {
            string uploadFolder = Path.Combine(webHostEnvironment.WebRootPath, "Uploads");
            if (file == null || file.Length == 0)
            {
                throw new Exception("Please Enter Valid File");
            }
            string newFileURL = DateTime.Now.ToString() + "" + file.FileName;
            string newFileURL2 = Guid.NewGuid().ToString() + "" + file.FileName;
            using (var inputFile = new FileStream(Path.Combine(uploadFolder, newFileURL2), FileMode.Create))
            {
                await file.CopyToAsync(inputFile);
            }
            return newFileURL2;
        }
    }
}
