using AdventureWorks.Enterprise.Api.Data;
using AdventureWorks.Enterprise.Api.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.Enterprise.Api.Controllers
{
    /// <summary>
    /// Controlador API para gestionar productos, inventarios, órdenes de trabajo y subcategorías.
    /// Proporciona operaciones CRUD y consultas para productos y entidades relacionadas.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly AdventureWorksDbContext _context;

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="ProductsController"/>.
        /// </summary>
        /// <param name="context">El contexto de base de datos.</param>
        public ProductsController(AdventureWorksDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Obtiene todos los productos.
        /// </summary>
        /// <returns>Lista de productos.</returns>
        [HttpGet("GetAllProduct")]
        public async Task<ActionResult<IEnumerable<Product>>> GetAllProduct()
        {
            return await _context.Products.ToListAsync();
        }

        /// <summary>
        /// Obtiene un producto por su ID.
        /// </summary>
        /// <param name="id">ID del producto.</param>
        /// <returns>El producto si existe; de lo contrario, NotFound.</returns>
        [HttpGet("GetProduct/{id}")]
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            var entity = await _context.Products.FindAsync(id);
            if (entity == null)
                return NotFound();
            return entity;
        }

        /// <summary>
        /// Crea un nuevo producto.
        /// </summary>
        /// <param name="entity">Entidad producto a crear.</param>
        /// <returns>El producto creado.</returns>
        [HttpPost("CreateProduct")]
        public async Task<ActionResult<Product>> CreateProduct(Product entity)
        {
            _context.Products.Add(entity);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetProduct), new { id = entity.ProductId }, entity);
        }

        /// <summary>
        /// Actualiza un producto existente.
        /// </summary>
        /// <param name="id">ID del producto.</param>
        /// <param name="entity">Entidad producto actualizada.</param>
        /// <returns>NoContent si es exitoso; de lo contrario, BadRequest o NotFound.</returns>
        [HttpPut("UpdateProduct/{id}")]
        public async Task<IActionResult> UpdateProduct(int id, Product entity)
        {
            if (id != entity.ProductId)
                return BadRequest();

            _context.Entry(entity).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Products.AnyAsync(e => e.ProductId == id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        /// <summary>
        /// Elimina un producto por su ID.
        /// </summary>
        /// <param name="id">ID del producto.</param>
        /// <returns>NoContent si es exitoso; de lo contrario, NotFound.</returns>
        [HttpDelete("DeleteProduct/{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var entity = await _context.Products.FindAsync(id);
            if (entity == null)
                return NotFound();

            _context.Products.Remove(entity);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        /// <summary>
        /// Obtiene todos los registros de inventario de productos.
        /// </summary>
        /// <returns>Lista de inventarios de productos.</returns>
        [HttpGet("GetAllProductInventory")]
        public async Task<ActionResult<IEnumerable<ProductInventory>>> GetAllProductInventory()
        {
            return await _context.ProductInventories.ToListAsync();
        }

        /// <summary>
        /// Obtiene un registro de inventario de producto por IDs de producto y ubicación.
        /// </summary>
        /// <param name="productId">ID del producto.</param>
        /// <param name="locationId">ID de la ubicación.</param>
        /// <returns>El registro de inventario si existe; de lo contrario, NotFound.</returns>
        [HttpGet("GetProductInventory/{productId}/{locationId}")]
        public async Task<ActionResult<ProductInventory>> GetProductInventory(int productId, short locationId)
        {
            var entity = await _context.ProductInventories.FindAsync(productId, locationId);
            if (entity == null)
                return NotFound();
            return entity;
        }

        /// <summary>
        /// Crea un nuevo registro de inventario de producto.
        /// </summary>
        /// <param name="entity">Entidad inventario de producto a crear.</param>
        /// <returns>El registro de inventario creado.</returns>
        [HttpPost("CreateProductInventory")]
        public async Task<ActionResult<ProductInventory>> CreateProductInventory(ProductInventory entity)
        {
            _context.ProductInventories.Add(entity);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetProductInventory), new { productId = entity.ProductId, locationId = entity.LocationId }, entity);
        }

        /// <summary>
        /// Actualiza un registro de inventario de producto existente.
        /// </summary>
        /// <param name="productId">ID del producto.</param>
        /// <param name="locationId">ID de la ubicación.</param>
        /// <param name="entity">Entidad inventario actualizada.</param>
        /// <returns>NoContent si es exitoso; de lo contrario, BadRequest o NotFound.</returns>
        [HttpPut("UpdateProductInventory/{productId}/{locationId}")]
        public async Task<IActionResult> UpdateProductInventory(int productId, short locationId, ProductInventory entity)
        {
            if (productId != entity.ProductId || locationId != entity.LocationId)
                return BadRequest();

            _context.Entry(entity).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.ProductInventories.AnyAsync(e => e.ProductId == productId && e.LocationId == locationId))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        /// <summary>
        /// Elimina un registro de inventario de producto por IDs de producto y ubicación.
        /// </summary>
        /// <param name="productId">ID del producto.</param>
        /// <param name="locationId">ID de la ubicación.</param>
        /// <returns>NoContent si es exitoso; de lo contrario, NotFound.</returns>
        [HttpDelete("DeleteProductInventory/{productId}/{locationId}")]
        public async Task<IActionResult> DeleteProductInventory(int productId, short locationId)
        {
            var entity = await _context.ProductInventories.FindAsync(productId, locationId);
            if (entity == null)
                return NotFound();

            _context.ProductInventories.Remove(entity);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        /// <summary>
        /// Obtiene productos con inventario bajo un umbral usando un procedimiento almacenado.
        /// </summary>
        /// <param name="threshold">Umbral de inventario.</param>
        /// <returns>Lista de productos con inventario bajo.</returns>
        [HttpGet("GetLowInventory/{threshold}")]
        public async Task<ActionResult<IEnumerable<LowInventoryDto>>> GetLowInventory(int threshold)
        {
            try
            {
                var result = await _context.Set<LowInventoryDto>()
                    .FromSqlRaw("EXEC dbo.Sp_GetLowInventory  {0}", threshold) 
                    .ToListAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /// <summary>
        /// Obtiene todas las órdenes de trabajo.
        /// </summary>
        /// <returns>Lista de órdenes de trabajo.</returns>
        [HttpGet("GetAllWorkOrder")]
        public async Task<ActionResult<IEnumerable<WorkOrder>>> GetAllWorkOrder()
        {
            return await _context.WorkOrders.ToListAsync();
        }

        /// <summary>
        /// Obtiene una orden de trabajo por su ID.
        /// </summary>
        /// <param name="id">ID de la orden de trabajo.</param>
        /// <returns>La orden de trabajo si existe; de lo contrario, NotFound.</returns>
        [HttpGet("GetWorkOrder/{id}")]
        public async Task<ActionResult<WorkOrder>> GetWorkOrder(int id)
        {
            var entity = await _context.WorkOrders.FindAsync(id);
            if (entity == null)
                return NotFound();
            return entity;
        }

        /// <summary>
        /// Crea una nueva orden de trabajo.
        /// </summary>
        /// <param name="entity">Entidad orden de trabajo a crear.</param>
        /// <returns>La orden de trabajo creada.</returns>
        [HttpPost("CreateWorkOrder")]
        public async Task<ActionResult<WorkOrder>> CreateWorkOrder(WorkOrder entity)
        {
            _context.WorkOrders.Add(entity);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetWorkOrder), new { id = entity.WorkOrderId }, entity);
        }

        /// <summary>
        /// Actualiza una orden de trabajo existente.
        /// </summary>
        /// <param name="id">ID de la orden de trabajo.</param>
        /// <param name="entity">Entidad orden de trabajo actualizada.</param>
        /// <returns>NoContent si es exitoso; de lo contrario, BadRequest o NotFound.</returns>
        [HttpPut("UpdateWorkOrder/{id}")]
        public async Task<IActionResult> UpdateWorkOrder(int id, WorkOrder entity)
        {
            if (id != entity.WorkOrderId)
                return BadRequest();

            _context.Entry(entity).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.WorkOrders.AnyAsync(e => e.WorkOrderId == id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        /// <summary>
        /// Elimina una orden de trabajo por su ID.
        /// </summary>
        /// <param name="id">ID de la orden de trabajo.</param>
        /// <returns>NoContent si es exitoso; de lo contrario, NotFound.</returns>
        [HttpDelete("DeleteWorkOrder/{id}")]
        public async Task<IActionResult> DeleteWorkOrder(int id)
        {
            var entity = await _context.WorkOrders.FindAsync(id);
            if (entity == null)
                return NotFound();

            _context.WorkOrders.Remove(entity);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        /// <summary>
        /// Obtiene todas las subcategorías de productos.
        /// </summary>
        /// <returns>Lista de subcategorías de productos.</returns>
        [HttpGet("GetAllProductSubcategory")]
        public async Task<ActionResult<IEnumerable<ProductSubcategory>>> GetAllProductSubcategory()
        {
            return await _context.ProductSubcategories.ToListAsync();
        }

        /// <summary>
        /// Obtiene una subcategoría de producto por su ID.
        /// </summary>
        /// <param name="id">ID de la subcategoría de producto.</param>
        /// <returns>La subcategoría si existe; de lo contrario, NotFound.</returns>
        [HttpGet("GetProductSubcategory/{id}")]
        public async Task<ActionResult<ProductSubcategory>> GetProductSubcategory(int id)
        {
            var entity = await _context.ProductSubcategories.FindAsync(id);
            if (entity == null)
                return NotFound();
            return entity;
        }

        /// <summary>
        /// Crea una nueva subcategoría de producto.
        /// </summary>
        /// <param name="entity">Entidad subcategoría a crear.</param>
        /// <returns>La subcategoría creada.</returns>
        [HttpPost("CreateProductSubcategory")]
        public async Task<ActionResult<ProductSubcategory>> CreateProductSubcategory(ProductSubcategory entity)
        {
            _context.ProductSubcategories.Add(entity);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetProductSubcategory), new { id = entity.ProductSubcategoryId }, entity);
        }

        /// <summary>
        /// Actualiza una subcategoría de producto existente.
        /// </summary>
        /// <param name="id">ID de la subcategoría de producto.</param>
        /// <param name="entity">Entidad subcategoría actualizada.</param>
        /// <returns>NoContent si es exitoso; de lo contrario, BadRequest o NotFound.</returns>
        [HttpPut("UpdateProductSubcategory/{id}")]
        public async Task<IActionResult> UpdateProductSubcategory(int id, ProductSubcategory entity)
        {
            if (id != entity.ProductSubcategoryId)
                return BadRequest();

            _context.Entry(entity).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.ProductSubcategories.AnyAsync(e => e.ProductSubcategoryId == id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        /// <summary>
        /// Elimina una subcategoría de producto por su ID.
        /// </summary>
        /// <param name="id">ID de la subcategoría de producto.</param>
        /// <returns>NoContent si es exitoso; de lo contrario, NotFound.</returns>
        [HttpDelete("DeleteProductSubcategory/{id}")]
        public async Task<IActionResult> DeleteProductSubcategory(int id)
        {
            var entity = await _context.ProductSubcategories.FindAsync(id);
            if (entity == null)
                return NotFound();

            _context.ProductSubcategories.Remove(entity);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        /// <summary>
        /// Obtiene todos los registros de la vista de lista de productos.
        /// </summary>
        /// <returns>Lista de registros de la vista de productos.</returns>
        [HttpGet("GetAllProductListView")]
        public async Task<ActionResult<IEnumerable<VProductList>>> GetAllProductListView()
        {
            return await _context.Set<VProductList>().ToListAsync();
        }

        /// <summary>
        /// Obtiene un registro de la vista de lista de productos por ID de producto.
        /// </summary>
        /// <param name="productId">ID del producto.</param>
        /// <returns>El registro si existe; de lo contrario, NotFound.</returns>
        [HttpGet("GetProductListView/{productId}")]
        public async Task<ActionResult<VProductList>> GetProductListView(int productId)
        {
            var entity = await _context.Set<VProductList>()
                .FirstOrDefaultAsync(v => v.ProductId == productId);

            if (entity == null)
                return NotFound();

            return entity;
        }
    }
}