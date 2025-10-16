using AdventureWorks.Enterprise.Api.Controllers;
using AdventureWorks.Enterprise.Api.Data;
using AdventureWorks.Enterprise.Api.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace AdventureWorks.Enterprise.Api.Tests
{
    /// <summary>
    /// Pruebas unitarias para EmployeesController que cubren casos de éxito y fallo.
    /// </summary>
    public class EmployeesControllerTests
    {
        /// <summary>
        /// Verifica que CreateEmployee retorna CreatedAtAction cuando el modelo es válido.
        /// </summary>
        [Fact]
        public async Task CreateEmployee_ReturnsCreatedAtAction_WhenModelIsValid()
        {
            var options = new DbContextOptionsBuilder<AdventureWorksDbContext>()
                .UseInMemoryDatabase("CreateEmployee_Success")
                .Options;
            using var context = new AdventureWorksDbContext(options);
            var controller = new EmployeesController(context);
            var employee = new Employee { BusinessEntityId = 1, BirthDate = new DateTime(1990,1,1) , Gender = "F", MaritalStatus = "M" };

            var result = await controller.CreateEmployee(employee);

            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(controller.GetEmployee), createdResult.ActionName);
            Assert.Equal(employee, createdResult.Value);
        }

        /// <summary>
        /// Verifica que UpdateEmployee retorna BadRequest cuando el id no coincide.
        /// </summary>
        [Fact]
        public async Task UpdateEmployee_ReturnsBadRequest_WhenIdDoesNotMatch()
        {
            var options = new DbContextOptionsBuilder<AdventureWorksDbContext>()
                .UseInMemoryDatabase("UpdateEmployee_BadRequest")
                .Options;
            using var context = new AdventureWorksDbContext(options);
            var controller = new EmployeesController(context);
            var employee = new Employee { BusinessEntityId = 2, BirthDate = new DateTime(1990, 1, 1), Gender = "F", MaritalStatus = "M" };

            var result = await controller.UpdateEmployee(1, employee);

            Assert.IsType<BadRequestResult>(result);
        }

        /// <summary>
        /// Verifica que CreateDepartment retorna CreatedAtAction cuando el modelo es válido.
        /// </summary>
        [Fact]
        public async Task CreateDepartment_ReturnsCreatedAtAction_WhenModelIsValid()
        {
            var options = new DbContextOptionsBuilder<AdventureWorksDbContext>()
                .UseInMemoryDatabase("CreateDepartment_Success")
                .Options;
            using var context = new AdventureWorksDbContext(options);
            var controller = new EmployeesController(context);
            var department = new Department { DepartmentId = 1, Name = "IT", GroupName = "Tech" };

            var result = await controller.CreateDepartment(department);

            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(controller.GetDepartment), createdResult.ActionName);
            Assert.Equal(department, createdResult.Value);
        }

        /// <summary>
        /// Verifica que UpdateDepartment retorna BadRequest cuando el id no coincide.
        /// </summary>
        [Fact]
        public async Task UpdateDepartment_ReturnsBadRequest_WhenIdDoesNotMatch()
        {
            var options = new DbContextOptionsBuilder<AdventureWorksDbContext>()
                .UseInMemoryDatabase("UpdateDepartment_BadRequest")
                .Options;
            using var context = new AdventureWorksDbContext(options);
            var controller = new EmployeesController(context);
            var department = new Department { DepartmentId = 2, Name = "HR", GroupName = "Admin" };

            var result = await controller.UpdateDepartment(1, department);

            Assert.IsType<BadRequestResult>(result);
        }

        /// <summary>
        /// Verifica que CreateEmployeeDepartmentHistory retorna CreatedAtAction cuando el modelo es válido.
        /// </summary>
        [Fact]
        public async Task CreateEmployeeDepartmentHistory_ReturnsCreatedAtAction_WhenModelIsValid()
        {
            var options = new DbContextOptionsBuilder<AdventureWorksDbContext>()
                .UseInMemoryDatabase("CreateEmployeeDepartmentHistory_Success")
                .Options;
            using var context = new AdventureWorksDbContext(options);
            var controller = new EmployeesController(context);
            var history = new EmployeeDepartmentHistory
            {
                BusinessEntityId = 1,
                DepartmentId = 1,
                ShiftId = 1,
                StartDate = new DateTime(2020, 1, 1)
            };

            var result = await controller.CreateEmployeeDepartmentHistory(history);

            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(controller.GetEmployeeDepartmentHistory), createdResult.ActionName);
            Assert.Equal(history, createdResult.Value);
        }

        /// <summary>
        /// Verifica que UpdateEmployeeDepartmentHistory retorna BadRequest cuando las claves no coinciden.
        /// </summary>
        [Fact]
        public async Task UpdateEmployeeDepartmentHistory_ReturnsBadRequest_WhenKeysDoNotMatch()
        {
            var options = new DbContextOptionsBuilder<AdventureWorksDbContext>()
                .UseInMemoryDatabase("UpdateEmployeeDepartmentHistory_BadRequest")
                .Options;
            using var context = new AdventureWorksDbContext(options);
            var controller = new EmployeesController(context);
            var history = new EmployeeDepartmentHistory
            {
                BusinessEntityId = 2,
                DepartmentId = 2,
                ShiftId = 2,
                StartDate = new DateTime(2021, 1, 1)
            };

            var result = await controller.UpdateEmployeeDepartmentHistory(
                1, 1, 1, new DateTime(2020, 1, 1), history);

            Assert.IsType<BadRequestResult>(result);
        }
    }
}