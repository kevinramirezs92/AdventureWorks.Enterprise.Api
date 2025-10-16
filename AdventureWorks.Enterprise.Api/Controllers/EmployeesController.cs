using AdventureWorks.Enterprise.Api.Data;
using AdventureWorks.Enterprise.Api.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.Enterprise.Api.Controllers
{
    /// <summary>
    /// API Controller for managing employees, departments, and employee department history.
    /// Provides CRUD operations and queries for employees, departments, and related views.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly AdventureWorksDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="EmployeesController"/> class.
        /// </summary>
        /// <param name="context">The database context.</param>
        public EmployeesController(AdventureWorksDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Gets all employees.
        /// </summary>
        /// <returns>A list of all employees.</returns>
        [HttpGet("GetAllEmployee")]
        public async Task<ActionResult<IEnumerable<Employee>>> GetAllEmployee()
        {
            return await _context.Employees.ToListAsync();
        }

        /// <summary>
        /// Gets an employee by business entity ID.
        /// </summary>
        /// <param name="id">The business entity ID of the employee.</param>
        /// <returns>The employee if found; otherwise, NotFound.</returns>
        [HttpGet("GetEmployee/{id}")]
        public async Task<ActionResult<Employee>> GetEmployee(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
                return NotFound();
            return employee;
        }

        /// <summary>
        /// Creates a new employee.
        /// </summary>
        /// <param name="employee">The employee entity to create.</param>
        /// <returns>The created employee.</returns>
        [HttpPost("CreateEmployee")]
        public async Task<ActionResult<Employee>> CreateEmployee(Employee employee)
        {
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetEmployee), new { id = employee.BusinessEntityId }, employee);
        }

        /// <summary>
        /// Updates an existing employee.
        /// </summary>
        /// <param name="id">The business entity ID of the employee.</param>
        /// <param name="employee">The updated employee entity.</param>
        /// <returns>NoContent if successful; otherwise, BadRequest or NotFound.</returns>
        [HttpPut("UpdateEmployee/{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, Employee employee)
        {
            if (id != employee.BusinessEntityId)
                return BadRequest();

            _context.Entry(employee).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Employees.AnyAsync(e => e.BusinessEntityId == id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        /// <summary>
        /// Deletes an employee by business entity ID.
        /// </summary>
        /// <param name="id">The business entity ID of the employee.</param>
        /// <returns>NoContent if successful; otherwise, NotFound.</returns>
        [HttpDelete("DeleteEmployee/{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
                return NotFound();

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        /// <summary>
        /// Gets employees considered "old" by business logic.
        /// </summary>
        /// <returns>A list of old employees.</returns>
        [HttpGet("old-employees")]
        public async Task<ActionResult<IEnumerable<OldEmployeeDto>>> GetOldEmployees()
        {
            var result = await _context.Set<OldEmployeeDto>()
                .FromSqlRaw("EXEC Sp_OldEmployee")
                .ToListAsync();

            return Ok(result);
        }

        /// <summary>
        /// Gets all departments.
        /// </summary>
        /// <returns>A list of all departments.</returns>
        [HttpGet("GetAllDepartment")]
        public async Task<ActionResult<IEnumerable<Department>>> GetAllDepartment()
        {
            return await _context.Departments.ToListAsync();
        }

        /// <summary>
        /// Gets a department by department ID.
        /// </summary>
        /// <param name="id">The department ID.</param>
        /// <returns>The department if found; otherwise, NotFound.</returns>
        [HttpGet("GetDepartment/{id}")]
        public async Task<ActionResult<Department>> GetDepartment(short id)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department == null)
                return NotFound();
            return department;
        }

        /// <summary>
        /// Creates a new department.
        /// </summary>
        /// <param name="department">The department entity to create.</param>
        /// <returns>The created department.</returns>
        [HttpPost("CreateDepartment")]
        public async Task<ActionResult<Department>> CreateDepartment(Department department)
        {
            _context.Departments.Add(department);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetDepartment), new { id = department.DepartmentId }, department);
        }

        /// <summary>
        /// Updates an existing department.
        /// </summary>
        /// <param name="id">The department ID.</param>
        /// <param name="department">The updated department entity.</param>
        /// <returns>NoContent if successful; otherwise, BadRequest or NotFound.</returns>
        [HttpPut("UpdateDepartment/{id}")]
        public async Task<IActionResult> UpdateDepartment(short id, Department department)
        {
            if (id != department.DepartmentId)
                return BadRequest();

            _context.Entry(department).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Departments.AnyAsync(e => e.DepartmentId == id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        /// <summary>
        /// Deletes a department by department ID.
        /// </summary>
        /// <param name="id">The department ID.</param>
        /// <returns>NoContent if successful; otherwise, NotFound.</returns>
        [HttpDelete("DeleteDepartment/{id}")]
        public async Task<IActionResult> DeleteDepartment(short id)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department == null)
                return NotFound();

            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        /// <summary>
        /// Gets all employee department history records.
        /// </summary>
        /// <returns>A list of all employee department history records.</returns>
        [HttpGet("GetAllEmployeeDepartmentHistory")]
        public async Task<ActionResult<IEnumerable<EmployeeDepartmentHistory>>> GetAllEmployeeDepartmentHistory()
        {
            return await _context.EmployeeDepartmentHistories.ToListAsync();
        }

        /// <summary>
        /// Gets an employee department history record by composite key.
        /// </summary>
        /// <param name="businessEntityId">The business entity ID.</param>
        /// <param name="departmentId">The department ID.</param>
        /// <param name="shiftId">The shift ID.</param>
        /// <param name="startDate">The start date.</param>
        /// <returns>The record if found; otherwise, NotFound.</returns>
        [HttpGet("GetEmployeeDepartmentHistory/{businessEntityId}/{departmentId}/{shiftId}/{startDate}")]
        public async Task<ActionResult<EmployeeDepartmentHistory>> GetEmployeeDepartmentHistory(int businessEntityId, short departmentId, byte shiftId, DateTime startDate)
        {
            var entity = await _context.EmployeeDepartmentHistories.FindAsync(businessEntityId, departmentId, shiftId, startDate);
            if (entity == null)
                return NotFound();
            return entity;
        }

        /// <summary>
        /// Creates a new employee department history record.
        /// </summary>
        /// <param name="entity">The entity to create.</param>
        /// <returns>The created record.</returns>
        [HttpPost("CreateEmployeeDepartmentHistory")]
        public async Task<ActionResult<EmployeeDepartmentHistory>> CreateEmployeeDepartmentHistory(EmployeeDepartmentHistory entity)
        {
            _context.EmployeeDepartmentHistories.Add(entity);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetEmployeeDepartmentHistory), new
            {
                businessEntityId = entity.BusinessEntityId,
                departmentId = entity.DepartmentId,
                shiftId = entity.ShiftId,
                startDate = entity.StartDate
            }, entity);
        }

        /// <summary>
        /// Updates an existing employee department history record.
        /// </summary>
        /// <param name="businessEntityId">The business entity ID.</param>
        /// <param name="departmentId">The department ID.</param>
        /// <param name="shiftId">The shift ID.</param>
        /// <param name="startDate">The start date.</param>
        /// <param name="entity">The updated entity.</param>
        /// <returns>NoContent if successful; otherwise, BadRequest or NotFound.</returns>
        [HttpPut("UpdateEmployeeDepartmentHistory/{businessEntityId}/{departmentId}/{shiftId}/{startDate}")]
        public async Task<IActionResult> UpdateEmployeeDepartmentHistory(int businessEntityId, short departmentId, byte shiftId, DateTime startDate, EmployeeDepartmentHistory entity)
        {
            if (businessEntityId != entity.BusinessEntityId ||
                departmentId != entity.DepartmentId ||
                shiftId != entity.ShiftId ||
                startDate != entity.StartDate)
                return BadRequest();

            _context.Entry(entity).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.EmployeeDepartmentHistories.AnyAsync(e =>
                    e.BusinessEntityId == businessEntityId &&
                    e.DepartmentId == departmentId &&
                    e.ShiftId == shiftId &&
                    e.StartDate == startDate))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        /// <summary>
        /// Deletes an employee department history record by composite key.
        /// </summary>
        /// <param name="businessEntityId">The business entity ID.</param>
        /// <param name="departmentId">The department ID.</param>
        /// <param name="shiftId">The shift ID.</param>
        /// <param name="startDate">The start date.</param>
        /// <returns>NoContent if successful; otherwise, NotFound.</returns>
        [HttpDelete("DeleteEmployeeDepartmentHistory/{businessEntityId}/{departmentId}/{shiftId}/{startDate}")]
        public async Task<IActionResult> DeleteEmployeeDepartmentHistory(int businessEntityId, short departmentId, byte shiftId, DateTime startDate)
        {
            var entity = await _context.EmployeeDepartmentHistories.FindAsync(businessEntityId, departmentId, shiftId, startDate);
            if (entity == null)
                return NotFound();

            _context.EmployeeDepartmentHistories.Remove(entity);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        /// <summary>
        /// Gets all employee view records.
        /// </summary>
        /// <returns>A list of all employee view records.</returns>
        [HttpGet("GetAllEmployeeView")]
        public async Task<ActionResult<IEnumerable<VEmployee>>> GetAllEmployeeView()
        {
            return await _context.Set<VEmployee>().ToListAsync();
        }

        /// <summary>
        /// Gets employee view records by business entity ID.
        /// </summary>
        /// <param name="businessEntityId">The business entity ID.</param>
        /// <returns>A list of employee view records if found; otherwise, NotFound.</returns>
        [HttpGet("GetEmployeeView/{businessEntityId}")]
        public async Task<ActionResult<IEnumerable<VEmployee>>> GetEmployeeView(int businessEntityId)
        {
            var result = await _context.Set<VEmployee>()
                .Where(v => v.BusinessEntityId == businessEntityId)
                .ToListAsync();

            if (result == null || result.Count == 0)
                return NotFound();

            return result;
        }

        /// <summary>
        /// Gets all employee department view records.
        /// </summary>
        /// <returns>A list of all employee department view records.</returns>
        [HttpGet("GetAllEmployeeDepartmentView")]
        public async Task<ActionResult<IEnumerable<VEmployeeDepartment>>> GetAllEmployeeDepartmentView()
        {
            return await _context.Set<VEmployeeDepartment>().ToListAsync();
        }

        /// <summary>
        /// Gets employee department view records by business entity ID.
        /// </summary>
        /// <param name="businessEntityId">The business entity ID.</param>
        /// <returns>A list of employee department view records if found; otherwise, NotFound.</returns>
        [HttpGet("GetEmployeeDepartmentView/{businessEntityId}")]
        public async Task<ActionResult<IEnumerable<VEmployeeDepartment>>> GetEmployeeDepartmentView(int businessEntityId)
        {
            var result = await _context.Set<VEmployeeDepartment>()
                .Where(v => v.BusinessEntityId == businessEntityId)
                .ToListAsync();

            if (result == null || result.Count == 0)
                return NotFound();

            return result;
        }

        /// <summary>
        /// Gets all employee department history view records.
        /// </summary>
        /// <returns>A list of all employee department history view records.</returns>
        [HttpGet("GetAllEmployeeDepartmentHistoryView")]
        public async Task<ActionResult<IEnumerable<VEmployeeDepartmentHistory>>> GetAllEmployeeDepartmentHistoryView()
        {
            return await _context.Set<VEmployeeDepartmentHistory>().ToListAsync();
        }

        /// <summary>
        /// Gets employee department history view records by business entity ID.
        /// </summary>
        /// <param name="businessEntityId">The business entity ID.</param>
        /// <returns>A list of employee department history view records if found; otherwise, NotFound.</returns>
        [HttpGet("GetEmployeeDepartmentHistoryView/{businessEntityId}")]
        public async Task<ActionResult<IEnumerable<VEmployeeDepartmentHistory>>> GetEmployeeDepartmentHistoryView(int businessEntityId)
        {
            var result = await _context.Set<VEmployeeDepartmentHistory>()
                .Where(v => v.BusinessEntityId == businessEntityId)
                .ToListAsync();

            if (result == null || result.Count == 0)
                return NotFound();

            return result;
        }
     
    }
}