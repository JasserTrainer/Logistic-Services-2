namespace Logistic_Services.DTOs
{
    public class SelectedServiceDTO
    {
        public int Id { get; set; }
        public string ServiceName { get; set; }
        public string Note { get; set; }
        public string Unit { get; set; }
        public float Price { get; set; }
        public string EmployeeName { get; set; }

        public bool? IsApproved { get; set; }
        public bool? IsComplete { get; set; }
        public string LastModificationDate { get; set; }
    }
}
