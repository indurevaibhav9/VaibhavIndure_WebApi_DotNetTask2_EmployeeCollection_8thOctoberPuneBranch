using WebApi_DotNetTask2_EmployeeCollection.Models;

namespace WebApi_DotNetTask2_EmployeeCollection.Repositories
{
    public interface IEmployeeRepository
    {
        public Employee GetEmployeeById(int id);
        public IEnumerable<Employee> GetAllEmployees();
        public IEnumerable<Employee> GetEmployeesByDepartment(string department);
        public int AddEmployee(Employee employee);
        public Employee UpdateEmployee(int id, Employee employee);
        public bool DeleteEmployee(int id);
        public Employee? UpdateEmployeeEmail(int id, string email);
    }
}
