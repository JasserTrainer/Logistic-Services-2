namespace Logistic_Services.DTOs
{
    public class OrderDTO
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string CreatedDate { get; set; }
        public string CompletedDate { get; set; }
        public string ServiceDate { get; set; }
        public string PhoneNumber { get; set; }
        public string UserName { get; set; }
        public float TotalPrice { get; set; }
        public string Status { get; set; }
        public bool? IsApproved { get; set; }
        public bool IsComplete { get; set; }
    }
}
