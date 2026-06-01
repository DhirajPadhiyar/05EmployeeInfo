using System.ComponentModel.DataAnnotations;

namespace _05EmployeeInfo.Models
{
    public class Employee
    {
     
        public int employeeID { get; set; }
       
        public string employeeName { get; set; }
        
        public string employeeDepartment { get; set; }
       
        public string employeeSalary { get; set; }

    }
}
