namespace EmployeeManagement.API.Helpers
{
    public class EmployeeFilterParams
    {
        public string? Department { get; set; }
        public bool? IsActive { get; set; }
        public decimal? MinSalary { get; set; }
        public decimal? MaxSalary { get; set; }
        public string? Search { get; set; }
    }
}
