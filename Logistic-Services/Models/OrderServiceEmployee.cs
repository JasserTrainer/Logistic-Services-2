namespace Logistic_Services.Models
{
    public class OrderServiceEmployee : MainEntity
    {
        public int OrderId { get; set; }
        public int ServiceId { get; set; }
        public int? EmployeeId { get; set; }
        public string? Note { get; set; }
        public int Units { get; set; }
    }
}
