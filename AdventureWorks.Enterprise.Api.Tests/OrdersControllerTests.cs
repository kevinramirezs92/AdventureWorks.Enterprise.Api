using AdventureWorks.Enterprise.Api.Controllers;
using AdventureWorks.Enterprise.Api.Data;
using AdventureWorks.Enterprise.Api.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace AdventureWorks.Enterprise.Api.Tests
{
    /// <summary>
    /// Pruebas unitarias para el controlador OrdersController que cubren casos de éxito y fallo.
    /// </summary>
    public class OrdersControllerTests
    {
        /// <summary>
        /// Verifica que CreateSalesOrderHeader retorna CreatedAtAction cuando el modelo es válido.
        /// </summary>
        [Fact]
        public async Task CreateSalesOrderHeader_ReturnsCreatedAtAction_WhenModelIsValid()
        {
            var options = new DbContextOptionsBuilder<AdventureWorksDbContext>()
                .UseInMemoryDatabase("CreateSalesOrderHeader_Success")
                .Options;
            using var context = new AdventureWorksDbContext(options);
            var controller = new OrdersController(context);
            var order = new SalesOrderHeader { SalesOrderId = 1, Status = 1 };

            var result = await controller.CreateSalesOrderHeader(order);

            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(controller.GetSalesOrderHeader), createdResult.ActionName);
            Assert.Equal(order, createdResult.Value);
        }

        /// <summary>
        /// Verifica que UpdateSalesOrderHeader retorna BadRequest cuando el id no coincide.
        /// </summary>
        [Fact]
        public async Task UpdateSalesOrderHeader_ReturnsBadRequest_WhenIdDoesNotMatch()
        {
            var options = new DbContextOptionsBuilder<AdventureWorksDbContext>()
                .UseInMemoryDatabase("UpdateSalesOrderHeader_BadRequest")
                .Options;
            using var context = new AdventureWorksDbContext(options);
            var controller = new OrdersController(context);
            var order = new SalesOrderHeader { SalesOrderId = 2, Status = 1 };

            var result = await controller.UpdateSalesOrderHeader(1, order);

            Assert.IsType<BadRequestResult>(result);
        }

        /// <summary>
        /// Verifica que CreateSalesOrderDetail retorna CreatedAtAction cuando el modelo es válido.
        /// </summary>
        [Fact]
        public async Task CreateSalesOrderDetail_ReturnsCreatedAtAction_WhenModelIsValid()
        {
            var options = new DbContextOptionsBuilder<AdventureWorksDbContext>()
                .UseInMemoryDatabase("CreateSalesOrderDetail_Success")
                .Options;
            using var context = new AdventureWorksDbContext(options);
            var controller = new OrdersController(context);
            var detail = new SalesOrderDetail { SalesOrderId = 1, SalesOrderDetailId = 1, OrderQty = 5 };

            var result = await controller.CreateSalesOrderDetail(detail);

            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(controller.GetSalesOrderDetail), createdResult.ActionName);
            Assert.Equal(detail, createdResult.Value);
        }

        /// <summary>
        /// Verifica que UpdateSalesOrderDetail retorna BadRequest cuando las claves no coinciden.
        /// </summary>
        [Fact]
        public async Task UpdateSalesOrderDetail_ReturnsBadRequest_WhenKeysDoNotMatch()
        {
            var options = new DbContextOptionsBuilder<AdventureWorksDbContext>()
                .UseInMemoryDatabase("UpdateSalesOrderDetail_BadRequest")
                .Options;
            using var context = new AdventureWorksDbContext(options);
            var controller = new OrdersController(context);
            var detail = new SalesOrderDetail { SalesOrderId = 2, SalesOrderDetailId = 2, OrderQty = 5 };

            var result = await controller.UpdateSalesOrderDetail(1, 1, detail);

            Assert.IsType<BadRequestResult>(result);
        }

        /// <summary>
        /// Verifica que CreateCustomer retorna CreatedAtAction cuando el modelo es válido.
        /// </summary>
        [Fact]
        public async Task CreateCustomer_ReturnsCreatedAtAction_WhenModelIsValid()
        {
            var options = new DbContextOptionsBuilder<AdventureWorksDbContext>()
                .UseInMemoryDatabase("CreateCustomer_Success")
                .Options;
            using var context = new AdventureWorksDbContext(options);
            var controller = new OrdersController(context);
            var customer = new Customer { CustomerId = 1, AccountNumber = "AW0001" };

            var result = await controller.CreateCustomer(customer);

            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(controller.GetCustomer), createdResult.ActionName);
            Assert.Equal(customer, createdResult.Value);
        }

        /// <summary>
        /// Verifica que UpdateCustomer retorna BadRequest cuando el id no coincide.
        /// </summary>
        [Fact]
        public async Task UpdateCustomer_ReturnsBadRequest_WhenIdDoesNotMatch()
        {
            var options = new DbContextOptionsBuilder<AdventureWorksDbContext>()
                .UseInMemoryDatabase("UpdateCustomer_BadRequest")
                .Options;
            using var context = new AdventureWorksDbContext(options);
            var controller = new OrdersController(context);
            var customer = new Customer { CustomerId = 2, AccountNumber = "AW0002" };

            var result = await controller.UpdateCustomer(1, customer);

            Assert.IsType<BadRequestResult>(result);
        }

        /// <summary>
        /// Verifica que CreateSalesPerson retorna CreatedAtAction cuando el modelo es válido.
        /// </summary>
        [Fact]
        public async Task CreateSalesPerson_ReturnsCreatedAtAction_WhenModelIsValid()
        {
            var options = new DbContextOptionsBuilder<AdventureWorksDbContext>()
                .UseInMemoryDatabase("CreateSalesPerson_Success")
                .Options;
            using var context = new AdventureWorksDbContext(options);
            var controller = new OrdersController(context);
            var salesPerson = new SalesPerson { BusinessEntityId = 1, SalesQuota = 1000 };

            var result = await controller.CreateSalesPerson(salesPerson);

            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(controller.GetSalesPerson), createdResult.ActionName);
            Assert.Equal(salesPerson, createdResult.Value);
        }

        /// <summary>
        /// Verifica que UpdateSalesPerson retorna BadRequest cuando el id no coincide.
        /// </summary>
        [Fact]
        public async Task UpdateSalesPerson_ReturnsBadRequest_WhenIdDoesNotMatch()
        {
            var options = new DbContextOptionsBuilder<AdventureWorksDbContext>()
                .UseInMemoryDatabase("UpdateSalesPerson_BadRequest")
                .Options;
            using var context = new AdventureWorksDbContext(options);
            var controller = new OrdersController(context);
            var salesPerson = new SalesPerson { BusinessEntityId = 2, SalesQuota = 2000 };

            var result = await controller.UpdateSalesPerson(1, salesPerson);

            Assert.IsType<BadRequestResult>(result);
        }
    }
}