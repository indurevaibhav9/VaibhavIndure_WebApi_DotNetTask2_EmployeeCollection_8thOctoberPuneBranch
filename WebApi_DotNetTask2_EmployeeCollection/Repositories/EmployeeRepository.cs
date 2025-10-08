using Microsoft.AspNetCore.Http.HttpResults;
using WebApi_DotNetTask2_EmployeeCollection.Models;

namespace WebApi_DotNetTask2_EmployeeCollection.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private static readonly List<Employee> Employees = new List<Employee>
        {
            new Employee { Id = 1, Name = "Arjun Singh", Department = "IT", Email = "arjun.singh@company.in" },
            new Employee { Id = 2, Name = "Priya Sharma", Department = "HR", Email = "priya.sharma@company.in" },
            new Employee { Id = 3, Name = "Ravi Kumar", Department = "Finance", Email = "ravi.kumar@company.in" },
            new Employee { Id = 4, Name = "Anita Patel", Department = "Marketing", Email = "anita.patel@company.in" },
            new Employee { Id = 5, Name = "Suresh Reddy", Department = "IT", Email = "suresh.reddy@company.in" },
            new Employee { Id = 6, Name = "Neha Gupta", Department = "Sales", Email = "neha.gupta@company.in" },
            new Employee { Id = 7, Name = "Vikram Desai", Department = "Finance", Email = "vikram.desai@company.in" },
            new Employee { Id = 8, Name = "Sunita Iyer", Department = "HR", Email = "sunita.iyer@company.in" }
        };
        public int AddEmployee(Employee employee)
        {
            Employees.Add(employee);
            return 1;  // one column affected in case of db insert
        }

        public bool DeleteEmployee(int id)
        {
            Employee employee = Employees.FirstOrDefault(e => e.Id == id);
            if(employee == null) return false;
            Employees.Remove(employee);
            return true;
        }

        public IEnumerable<Employee> GetAllEmployees()
        {
            return Employees;
        }

        public Employee GetEmployeeById(int id)
        {
            Employee employee = Employees.FirstOrDefault(e => e.Id == id);
            return employee;
        }

        public IEnumerable<Employee> GetEmployeesByDepartment(string department)
        {
            IEnumerable<Employee> employees = Employees.Where(e=> e.Department == department);
            return employees;
        }

        public Employee UpdateEmployee(int id, Employee employee)
        {
            Employee employee1 =  Employees.FirstOrDefault(e => e.Id == id);   
            if(employee1 == null) return null;   
            employee1.Name = employee.Name;
            employee1.Department = employee.Department;
            employee1.MobileNumber = employee.MobileNumber;
            employee1.Email = employee.Email;
            return employee1;
        }

        public Employee? UpdateEmployeeEmail(int id, string email)
        {
            Employee employee1 = Employees.FirstOrDefault(e => e.Id == id);
            if(employee1 == null) return null;        
            employee1.Email = email;
            return employee1;
        }
    }
}
