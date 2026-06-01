using System.ComponentModel.DataAnnotations;

namespace _05EmployeeInfo.Models
{
    public class Employee
    {
        [Key]
        public int employeeID { get; set; }
        [Required]
        public string employeeName { get; set; }
        [Required]
        public string employeeDepartment { get; set; }
        [Required]
        public string employeeSalary { get; set; }

    }
}
