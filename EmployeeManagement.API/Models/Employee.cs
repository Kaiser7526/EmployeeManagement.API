namespace EmployeeManagement.API.Models
{
    public class Employee
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string Department { get; set; } = null!;

        public decimal Salary { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        //public DateTime? ModifiedDate { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
