using AdventureWorks.Enterprise.Api.Controllers;
using AdventureWorks.Enterprise.Api.Data;
using AdventureWorks.Enterprise.Api.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace AdventureWorks.Enterprise.Api.Tests
{
    /// <summary>
    /// Pruebas unitarias para ProductsController que cubren casos de éxito y fallo.
    /// </summary>
    public class ProductsControllerTests
    {
        /// <summary>
        /// Verifica que CreateProduct retorna CreatedAtAction cuando el modelo es válido.
        /// </summary>
        [Fact]
        public async Task CreateProduct_ReturnsCreatedAtAction_WhenModelIsValid()
        {
            var options = new DbContextOptionsBuilder<AdventureWorksDbContext>()
                .UseInMemoryDatabase("CreateProduct_Success")
                .Options;
            using var context = new AdventureWorksDbContext(options);
            var controller = new ProductsController(context);
            var product = new Product
            {
                ProductId = 1,
                Name = "Test Product",
                ProductNumber = "TP-001",
                MakeFlag = true,
                FinishedGoodsFlag = true,
                SafetyStockLevel = 10,
                ReorderPoint = 5,
                StandardCost = 100,
                ListPrice = 150,
                DaysToManufacture = 1
            };

            var result = await controller.CreateProduct(product);

            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(controller.GetProduct), createdResult.ActionName);
            Assert.Equal(product, createdResult.Value);
        }

        /// <summary>
        /// Verifica que UpdateProduct retorna BadRequest cuando el id no coincide.
        /// </summary>
        [Fact]
        public async Task UpdateProduct_ReturnsBadRequest_WhenIdDoesNotMatch()
        {
            var options = new DbContextOptionsBuilder<AdventureWorksDbContext>()
                .UseInMemoryDatabase("UpdateProduct_BadRequest")
                .Options;
            using var context = new AdventureWorksDbContext(options);
            var controller = new ProductsController(context);
            var product = new Product
            {
                ProductId = 2,
                Name = "Test Product",
                ProductNumber = "TP-002",
                MakeFlag = true,
                FinishedGoodsFlag = true,
                SafetyStockLevel = 10,
                ReorderPoint = 5,
                StandardCost = 100,
                ListPrice = 150,
                DaysToManufacture = 1
            };

            var result = await controller.UpdateProduct(1, product);

            Assert.IsType<BadRequestResult>(result);
        }

        /// <summary>
        /// Verifica que CreateProductInventory retorna CreatedAtAction cuando el modelo es válido.
        /// </summary>
        [Fact]
        public async Task CreateProductInventory_ReturnsCreatedAtAction_WhenModelIsValid()
        {
            var options = new DbContextOptionsBuilder<AdventureWorksDbContext>()
                .UseInMemoryDatabase("CreateProductInventory_Success")
                .Options;
            using var context = new AdventureWorksDbContext(options);
            var controller = new ProductsController(context);
            var inventory = new ProductInventory
            {
                ProductId = 1,
                LocationId = 1,
                Quantity = 10
            };

            var result = await controller.CreateProductInventory(inventory);

            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(controller.GetProductInventory), createdResult.ActionName);
            Assert.Equal(inventory, createdResult.Value);
        }

        /// <summary>
        /// Verifica que UpdateProductInventory retorna BadRequest cuando las claves no coinciden.
        /// </summary>
        [Fact]
        public async Task UpdateProductInventory_ReturnsBadRequest_WhenKeysDoNotMatch()
        {
            var options = new DbContextOptionsBuilder<AdventureWorksDbContext>()
                .UseInMemoryDatabase("UpdateProductInventory_BadRequest")
                .Options;
            using var context = new AdventureWorksDbContext(options);
            var controller = new ProductsController(context);
            var inventory = new ProductInventory
            {
                ProductId = 2,
                LocationId = 2,
                Quantity = 10
            };

            var result = await controller.UpdateProductInventory(1, 1, inventory);

            Assert.IsType<BadRequestResult>(result);
        }

        /// <summary>
        /// Verifica que CreateWorkOrder retorna CreatedAtAction cuando el modelo es válido.
        /// </summary>
        [Fact]
        public async Task CreateWorkOrder_ReturnsCreatedAtAction_WhenModelIsValid()
        {
            var options = new DbContextOptionsBuilder<AdventureWorksDbContext>()
                .UseInMemoryDatabase("CreateWorkOrder_Success")
                .Options;
            using var context = new AdventureWorksDbContext(options);
            var controller = new ProductsController(context);
            var workOrder = new WorkOrder
            {
                WorkOrderId = 1,
                ProductId = 1,
                OrderQty = 5,
                ScrappedQty = 0,
                StartDate = System.DateTime.Now,
                EndDate = System.DateTime.Now.AddDays(1)
            };

            var result = await controller.CreateWorkOrder(workOrder);

            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(controller.GetWorkOrder), createdResult.ActionName);
            Assert.Equal(workOrder, createdResult.Value);
        }

        /// <summary>
        /// Verifica que UpdateWorkOrder retorna BadRequest cuando el id no coincide.
        /// </summary>
        [Fact]
        public async Task UpdateWorkOrder_ReturnsBadRequest_WhenIdDoesNotMatch()
        {
            var options = new DbContextOptionsBuilder<AdventureWorksDbContext>()
                .UseInMemoryDatabase("UpdateWorkOrder_BadRequest")
                .Options;
            using var context = new AdventureWorksDbContext(options);
            var controller = new ProductsController(context);
            var workOrder = new WorkOrder
            {
                WorkOrderId = 2,
                ProductId = 1,
                OrderQty = 5,
                ScrappedQty = 0,
                StartDate = System.DateTime.Now,
                EndDate = System.DateTime.Now.AddDays(1)
            };

            var result = await controller.UpdateWorkOrder(1, workOrder);

            Assert.IsType<BadRequestResult>(result);
        }

        /// <summary>
        /// Verifica que CreateProductSubcategory retorna CreatedAtAction cuando el modelo es válido.
        /// </summary>
        [Fact]
        public async Task CreateProductSubcategory_ReturnsCreatedAtAction_WhenModelIsValid()
        {
            var options = new DbContextOptionsBuilder<AdventureWorksDbContext>()
                .UseInMemoryDatabase("CreateProductSubcategory_Success")
                .Options;
            using var context = new AdventureWorksDbContext(options);
            var controller = new ProductsController(context);
            var subcategory = new ProductSubcategory
            {
                ProductSubcategoryId = 1,
                Name = "Test Subcategory"
            };

            var result = await controller.CreateProductSubcategory(subcategory);

            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(controller.GetProductSubcategory), createdResult.ActionName);
            Assert.Equal(subcategory, createdResult.Value);
        }

        /// <summary>
        /// Verifica que UpdateProductSubcategory retorna BadRequest cuando el id no coincide.
        /// </summary>
        [Fact]
        public async Task UpdateProductSubcategory_ReturnsBadRequest_WhenIdDoesNotMatch()
        {
            var options = new DbContextOptionsBuilder<AdventureWorksDbContext>()
                .UseInMemoryDatabase("UpdateProductSubcategory_BadRequest")
                .Options;
            using var context = new AdventureWorksDbContext(options);
            var controller = new ProductsController(context);
            var subcategory = new ProductSubcategory
            {
                ProductSubcategoryId = 2,
                Name = "Test Subcategory"
            };

            var result = await controller.UpdateProductSubcategory(1, subcategory);

            Assert.IsType<BadRequestResult>(result);
        }
    }
}
