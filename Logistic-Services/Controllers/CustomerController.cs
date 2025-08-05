using Logistic_Services.Context;
using Logistic_Services.DTOs;
using Logistic_Services.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mysqlx.Crud;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Logistic_Services.Controllers
{
    public class CustomerController : Controller
    {
        private readonly LogisticServicesDbContext dbContext;

        public CustomerController(LogisticServicesDbContext _dbContext)
        {
            dbContext = _dbContext;
        }
        public async Task<IActionResult> Index()
        {
            //Fetch Count User
            //Fetch Count Services
            //Fetch Count OrderCompleted
            var dashboard = new DashboardCounterDTO();
            dashboard.UserCount = await dbContext.Users.Where(x => x.IsDeleted == false).CountAsync();
            dashboard.ServiceCount = await dbContext.Services.Where(x => x.IsDeleted == false).CountAsync();
            dashboard.OrderCompleted = await dbContext.Orders.Where(x => x.IsDeleted == false
            && x.IsComplete == true).CountAsync();
            //Testimonials
            var testimoials = await (from user in dbContext.Users
                                     join comment in dbContext.Testimoials
                                     on user.Id equals comment.CustomerId
                                     where user.IsDeleted == false && user.UserType == "Customer"
                                     && comment.IsDeleted == false
                                     orderby comment.CreationDate descending
                                     select new UserTestimonailDTO
                                     {
                                         Id = comment.Id,
                                         Comment = comment.Comment,
                                         Image = user.Image == null ? "https://img.freepik.com/free-vector/blue-circle-with-white-user_78370-4707.jpg" : user.Image,
                                         Title = comment.Title,
                                         Date = comment.CreationDate.ToShortDateString(),
                                         IsDeleted = comment.IsDeleted,
                                         UserEmail = user.Email,
                                         UserName = user.FirstName + " " + user.LastName

                                     }).ToListAsync();
            return View(Tuple.Create<DashboardCounterDTO, List<UserTestimonailDTO>>(dashboard, testimoials));
        }
        public async Task<IActionResult> AboutUs()
        {
            //Get All Teams
            var teames = await (from user in dbContext.Users
                                where user.UserType == "Employee" && user.IsDeleted == false
                                orderby user.CreationDate ascending
                                select new EmployeeTeamDTO
                                {
                                    Id = user.Id,
                                    Image = user.Image == null ? "https://img.freepik.com/free-vector/blue-circle-with-white-user_78370-4707.jpg" : user.Image,
                                    Name = user.FirstName + " " + user.LastName,
                                    ServiceName = user.ServiceName == null ? "Not Specified" : user.ServiceName,
                                }).ToListAsync();
            return View(teames);
        }
        public async Task<IActionResult> Services()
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
                                      Category = category.Name,
                                      Image = service.Image == null ? "https://img.pikbest.com/png-images/service-logo-design-template-vector-element_1756087.png!sw800" : service.Image,
                                      Price = service.Price,
                                      Unit = service.Unit,
                                      Time = $"Since {service.CreationDate.ToShortTimeString()}"
                                  }).ToListAsync();

            return View(services);
        }
        public async Task<IActionResult> RequestService(int Id)
        {
            //Service Details With Order Filling Infos
            var query = await (from service in dbContext.Services
                               join category in dbContext.Categories
                               on service.CategoryId equals category.Id
                               where service.IsDeleted == false
                               && service.Id == Id
                               orderby service.CreationDate ascending
                               select new ServiceDTO
                               {
                                   Id = service.Id,
                                   Name = service.Name,
                                   Description = service.Description,
                                   Category = category.Name,
                                   Image = service.Image == null ?"" : service.Image,
                                   Price = service.Price,
                                   Unit = service.Unit,
                                   Time = $"Since {service.CreationDate.ToShortTimeString()}"
                               }).FirstOrDefaultAsync();
            return View(query);
        }
        [HttpPost]
        public async Task<IActionResult> RegisterService(int serviceId, string note, int unit)
        {
            var orderId = HttpContext.Session.GetInt32("OrderId");
            if (orderId != null)
            {


                var service = await dbContext.Services.FirstOrDefaultAsync(x => x.Id == serviceId);
                var order = await dbContext.Orders.FirstOrDefaultAsync(x => x.Id == orderId);
                if (order != null && service != null)
                {
                    order.TotalPrice += service.Price * unit;
                    order.UpdateDate = DateTime.Now;
                    dbContext.Update(order);
                    await dbContext.SaveChangesAsync();
                    OrderServiceEmployee orderService = new OrderServiceEmployee()
                    {
                        EmployeeId = null,
                        IsDeleted = false,
                        Note = note,
                        CreationDate = DateTime.Now,
                        UpdateDate = null,
                        ServiceId = serviceId,
                        OrderId = (int)orderId,
                        Units = unit
                    };
                    await dbContext.OrderServiceEmployees.AddAsync(orderService);
                    await dbContext.SaveChangesAsync();
                    if (orderService.Id > 0)
                    {
                        return RedirectToAction("CheckoutOrder", "Customer");
                    }
                    ViewBag.ErrorTitle = "Failed To Store The Selected Services";
                    ViewBag.Time = DateTime.Now.ToShortDateString();
                    ViewBag.ReturnController = "RegisterService";
                    ViewBag.ReturnAction = "Customer";
                    return RedirectToAction("Error");
                }
                else
                {
                    ViewBag.ErrorTitle = "Failed To Store The Selected Services";
                    ViewBag.ReturnController = "RegisterService";
                    ViewBag.ReturnAction = "Customer";
                    ViewBag.Time = DateTime.Now.ToShortDateString();
                    return RedirectToAction("Error");
                }
            }
            else
            {
                ViewBag.ErrorTitle = "No Any Order Was Available";
                ViewBag.Time = DateTime.Now.ToShortDateString();
                ViewBag.ReturnController = "RegisterService";
                ViewBag.ReturnAction = "Customer";
                return RedirectToAction("Error");
            }
        }
        public async Task<IActionResult> CheckoutOrder()
        {
            var query = new List<SelectedServiceDTO>();
            var orderId = HttpContext.Session.GetInt32("OrderId");
            if (orderId != null)
            {
                query = await (from item in dbContext.OrderServiceEmployees
                               join service in dbContext.Services on item.ServiceId equals service.Id
                               where item.IsDeleted == false && item.OrderId == orderId
                               orderby item.UpdateDate descending
                               select new SelectedServiceDTO
                               {
                                   Id = item.Id,
                                   ServiceName = service.Name,
                                   Note = item.Note,
                                   Unit = item.Units.ToString(),
                                   Price = item.Units * service.Price,
                                   EmployeeName = "No Assigned Yet",
                                   LastModificationDate = item.UpdateDate == null ? item.CreationDate.ToShortTimeString()
                                   : ((DateTime)item.UpdateDate).ToShortDateString()
                               }).ToListAsync();
            }
            return View(query);
        }
        [HttpGet]
        public async Task<IActionResult> RemoveSerivce(int Id)
        {
            var service = await dbContext.OrderServiceEmployees.FirstOrDefaultAsync(x => x.Id == Id);
            if (service != null)
            {
                dbContext.OrderServiceEmployees.Remove(service);
                await dbContext.SaveChangesAsync();
                return RedirectToAction("CheckoutOrder", "Customer");
            }
            else
            {
                ViewBag.ErrorTitle = "No Any Service To Remove";
                ViewBag.Time = DateTime.Now.ToShortDateString();
                ViewBag.ReturnController = "CheckoutOrder";
                ViewBag.ReturnAction = "Customer";
                return RedirectToAction("Error");
            }
        }
        [HttpPost]
        public async Task<IActionResult> CheckoutOrder(string title, string note, string address
            , string city, string region, DateTime servicedate, string visa, string code)
        {
            var orderId = HttpContext.Session.GetInt32("OrderId");
            if (orderId != null)
            {
                var order = await dbContext.Orders.FirstOrDefaultAsync(x => x.Id == orderId);
                if (order != null)
                {
                    var paymentMethod = await dbContext.PaymentMethods.FirstOrDefaultAsync
                        (x => x.VisaNumber == visa && x.IsDeleted == false
                        && x.Balance >= order.TotalPrice && x.Code == code);
                    if (paymentMethod != null)
                    {
                        order.Title = title;
                        order.Note = note;
                        order.Address = address;
                        order.City = city;
                        order.Region = region;
                        order.ServiceDate = servicedate;
                        order.UpdateDate = DateTime.Now;
                        order.CompletDate = null;
                        order.IsPaid = true;
                        order.IsApproved = null;
                        order.IsCheckedOut = true;
                        dbContext.Update(order);
                        await dbContext.SaveChangesAsync();
                    }
                    else
                    {
                        ViewBag.ErrorTitle = "Failed To Pay";
                        ViewBag.Time = DateTime.Now.ToShortDateString();
                        ViewBag.ReturnController = "CheckoutOrder";
                        ViewBag.ReturnAction = "Customer";
                        return RedirectToAction("Error");
                    }


                }
                var Id = HttpContext.Session.GetInt32("Id");
                if (Id != null)
                {


                    Models.Order neworder = new Models.Order()
                    {
                        CustomerId = (int)Id,
                        IsApproved = null,
                        Address = "",
                        City = "",
                        Region = "",
                        CompletDate = null,
                        CreationDate = DateTime.Now,
                        IsComplete = false,
                        IsDeleted = false,
                        IsPaid = false,
                        Note = "",
                        PaymentMethodId = null,
                        ServiceDate = null,
                        Title = $"New Order For ",
                        TotalPrice = 0,
                        UpdateDate = null,
                        IsCheckedOut = false,
                    };
                    await dbContext.Orders.AddAsync(neworder);
                    await dbContext.SaveChangesAsync();
                    if (neworder.Id > 0)
                        HttpContext.Session.SetInt32("OrderId", neworder.Id);
                    else
                    {
                        ViewBag.ErrorTitle = "Failed To Create Order";
                        ViewBag.Time = DateTime.Now.ToShortDateString();
                        ViewBag.ReturnController = "CheckoutOrder";
                        ViewBag.ReturnAction = "Customer";
                        return RedirectToAction("Error");

                    }
                }
                return RedirectToAction("MyOrderHistory");
            }
            else
            {
                ViewBag.ErrorTitle = "Failed To Checkout Order";
                ViewBag.ReturnController = "CheckoutOrder";
                ViewBag.ReturnAction = "Customer";
                ViewBag.Time = DateTime.Now.ToShortDateString();
                return RedirectToAction("Error");
            }

        }
        public async Task<IActionResult> MyOrderHistory()
        {
            var query = new List<OrderDTO>();
            var Id = HttpContext.Session.GetInt32("Id");
            if (Id != null)
            {
                ViewBag.IsThereComment = await dbContext.Testimoials.AnyAsync(
                    x=>x.IsDeleted == false && x.CustomerId == Id);
                query = await (from order in dbContext.Orders
                               where order.IsCheckedOut == true && order.IsPaid == true
                               && order.CustomerId == Id
                               orderby order.ServiceDate descending
                               select new OrderDTO
                               {
                                   Id = order.Id,
                                   Title = order.Title,
                                   Description = order.Note,
                                   CreatedDate = order.CreationDate.ToShortDateString(),
                                   CompletedDate = order.CompletDate == null ? "Not Completed Yet" : ((DateTime)order.CompletDate).ToShortDateString(),
                                   ServiceDate = order.ServiceDate == null ? ((DateTime)order.ServiceDate).ToShortDateString() : "Failed To Get",
                                   TotalPrice = order.TotalPrice == null ? 0 : (float)order.TotalPrice,
                                   Status = order.IsComplete == true ? "Completed" : "Pending"
                               }).ToListAsync();
            }
            return View(query);
        }

        public async Task<IActionResult> MyOrderDetails(int Id)
        {
           var  query = await (from item in dbContext.OrderServiceEmployees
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
                               EmployeeName = "No Assigned Yet",
                               LastModificationDate = item.UpdateDate == null ? item.CreationDate.ToShortTimeString()
                               : ((DateTime)item.UpdateDate).ToShortDateString()
                           }).ToListAsync();
            return View(query);
        }
        [HttpPost]
        public async Task<IActionResult> CreateComment(string title, string note)
        {
            var Id = HttpContext.Session.GetInt32("Id");
            if (Id != null)
            {
                Testimoial comment = new Testimoial()
                {
                    Comment = note,
                    Title = title,
                    CreationDate = DateTime.Now,
                    CustomerId = (int)Id,
                    IsDeleted = true,
                    UpdateDate = null
                };
                await dbContext.Testimoials.AddAsync(comment);
                await dbContext.SaveChangesAsync();
                if (comment.Id > 0)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    ViewBag.ErrorTitle = "Failed To Store Your Comment";
                    ViewBag.Time = DateTime.Now.ToShortDateString();
                    ViewBag.ReturnController = "MyOrderHistory";
                    ViewBag.ReturnAction = "Customer";
                    return RedirectToAction("Error");
                }
            }
            else
            {
                ViewBag.ErrorTitle = "Failed To Store to Store Comment";
                ViewBag.Time = DateTime.Now.ToShortDateString();
                ViewBag.ReturnController = "MyOrderHistory";
                ViewBag.ReturnAction = "Customer";
                return RedirectToAction("Error");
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

    }
}
