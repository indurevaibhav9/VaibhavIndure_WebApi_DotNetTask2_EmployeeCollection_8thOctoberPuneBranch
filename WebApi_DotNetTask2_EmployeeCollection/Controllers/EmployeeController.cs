using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApi_DotNetTask2_EmployeeCollection.Models;
using WebApi_DotNetTask2_EmployeeCollection.Repositories;

namespace WebApi_DotNetTask2_EmployeeCollection.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        IEmployeeRepository _repo;
        public EmployeeController(IEmployeeRepository repos) { 
            _repo = repos;
        }
        [HttpGet]
        public IActionResult Index() {
            return Ok("This is Defualt API endpoint");
        }

        [HttpGet("GetAll")]
        public IActionResult GetAllEmployee()
        {
            return Ok(_repo.GetAllEmployees());
        }

        [HttpGet("GetById/{id}")]
        public IActionResult GetEmployeeById([FromRoute]int id)
        {
            var employee = _repo.GetEmployeeById(id);
            if (employee == null) return NotFound($"Employee with id {id} not found");
            return Ok(employee);
        }

        [HttpGet("GetByDepartment")]
        public IActionResult GetEmployeeByDepartment([FromQuery] string department)
        {
            var employees = _repo.GetEmployeesByDepartment(department);
            if (!employees.Any()) return NotFound($"No employees found in department {department}");
            return Ok(employees);
        }

        [HttpPost("Add")]
        public IActionResult AddEmployee([FromBody] Employee employee)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = _repo.AddEmployee(employee);
            if (result == 0) return StatusCode(500, "A problem happened while handling your request.");
            return CreatedAtAction(nameof(GetEmployeeById), new { id = employee.Id }, employee);
        }

        [HttpDelete("delete/{id}")]
        public IActionResult DeleteEmployee([FromRoute] int id)
        {
            var result = _repo.DeleteEmployee(id);
            if (!result) return NotFound($"Employee with id {id} not found");
            return NoContent();
        }

        [HttpPut("update/{id}")]
        public IActionResult UpdateEmployee([FromRoute] int id, [FromBody] Employee employee)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var updatedEmployee = _repo.UpdateEmployee(id, employee);
            if (updatedEmployee == null) return NotFound($"Employee with id {id} not found");
            return Ok(updatedEmployee);
        }

        [HttpPatch("updateEmail")]
        public IActionResult UpdateEmployeeEmail([FromQuery] int id, [FromBody] string email)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var updatedEmployee = _repo.UpdateEmployeeEmail(id, email);
            if (updatedEmployee == null) return NotFound($"Employee with email {email} not found");
            return Ok(updatedEmployee);
        }



    }
}
