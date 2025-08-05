namespace Logistic_Services.DTOs
{
    public class DashboardCounterDTO
    {
        public int UserCount { get; set; }
        public int ServiceCount { get; set; }
        public int OrderCompleted { get; set; }
        public int CategoriesCount { get; set; }
        public int ProvidedServiceCount { get; set; }
        public int EmployeeCount { get; set; }
        public int Testimonails { get; set; } = 0;
    }
}
