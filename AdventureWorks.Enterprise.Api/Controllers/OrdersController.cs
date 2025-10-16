using AdventureWorks.Enterprise.Api.Data;
using AdventureWorks.Enterprise.Api.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.Enterprise.Api.Controllers
{
    /// <summary>
    /// Controlador API para gestionar órdenes, clientes, vendedores y detalles relacionados.
    /// Proporciona operaciones CRUD y consultas para encabezados de órdenes, detalles, clientes y vendedores.
    /// </summary>
    /// <summary>
    /// Controlador API para gestionar órdenes, clientes, vendedores y detalles relacionados.
    /// Proporciona operaciones CRUD y consultas para encabezados de órdenes, detalles, clientes y vendedores.
    /// </summary>
    /// <summary>
    /// Controlador API para gestionar órdenes, clientes, vendedores y detalles relacionados.
    /// Proporciona operaciones CRUD y consultas para encabezados de órdenes, detalles, clientes y vendedores.
    /// </summary>
    /// <summary>
    /// Controlador API para gestionar órdenes, clientes, vendedores y detalles relacionados.
    /// Proporciona operaciones CRUD y consultas para encabezados de órdenes, detalles, clientes y vendedores.
    /// </summary>
    /// <summary>
    /// Controlador API para gestionar órdenes, clientes, vendedores y detalles relacionados.
    /// Proporciona operaciones CRUD y consultas para encabezados de órdenes, detalles, clientes y vendedores.
    /// </summary>
    /// <summary>
    /// Controlador API para gestionar órdenes, clientes, vendedores y detalles relacionados.
    /// Proporciona operaciones CRUD y consultas para encabezados de órdenes, detalles, clientes y vendedores.
    /// </summary>
    /// <summary>
    /// Controlador API para gestionar órdenes, clientes, vendedores y detalles relacionados.
    /// Proporciona operaciones CRUD y consultas para encabezados de órdenes, detalles, clientes y vendedores.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly AdventureWorksDbContext _context;

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="OrdersController"/>.
        /// </summary>
        /// <param name="context">El contexto de base de datos.</param>
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="OrdersController"/>.
        /// </summary>
        /// <param name="context">El contexto de base de datos.</param>
        public OrdersController(AdventureWorksDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Obtiene todos los encabezados de órdenes de venta.
        /// </summary>
        /// <returns>Lista de encabezados de órdenes de venta.</returns>
        [HttpGet("GetAllSalesOrderHeader")]
        public async Task<ActionResult<IEnumerable<SalesOrderHeader>>> GetAllSalesOrderHeader()
        {
            return await _context.SalesOrderHeaders.ToListAsync();
        }

        /// <summary>
        /// Obtiene un encabezado de orden de venta por su ID.
        /// </summary>
        /// <param name="id">ID de la orden de venta.</param>
        /// <returns>El encabezado si existe; de lo contrario, NotFound.</returns>
        [HttpGet("GetSalesOrderHeader/{id}")]
        public async Task<ActionResult<SalesOrderHeader>> GetSalesOrderHeader(int id)
        {
            var entity = await _context.SalesOrderHeaders.FindAsync(id);
            if (entity == null)
                return NotFound();
            return entity;
        }

        /// <summary>
        /// Crea un nuevo encabezado de orden de venta.
        /// </summary>
        /// <param name="entity">Entidad encabezado de orden de venta a crear.</param>
        /// <returns>El encabezado creado.</returns>
        [HttpPost("CreateSalesOrderHeader")]
        public async Task<ActionResult<SalesOrderHeader>> CreateSalesOrderHeader(SalesOrderHeader entity)
        {
            _context.SalesOrderHeaders.Add(entity);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetSalesOrderHeader), new { id = entity.SalesOrderId }, entity);
        }

        /// <summary>
        /// Actualiza un encabezado de orden de venta existente.
        /// </summary>
        /// <param name="id">ID de la orden de venta.</param>
        /// <param name="entity">Entidad actualizada.</param>
        /// <returns>NoContent si es exitoso; de lo contrario, BadRequest o NotFound.</returns>
        [HttpPut("UpdateSalesOrderHeader/{id}")]
        public async Task<IActionResult> UpdateSalesOrderHeader(int id, SalesOrderHeader entity)
        {
            if (id != entity.SalesOrderId)
                return BadRequest();

            _context.Entry(entity).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.SalesOrderHeaders.AnyAsync(e => e.SalesOrderId == id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        [HttpDelete("DeleteSalesOrderHeader/{id}")]
        public async Task<IActionResult> DeleteSalesOrderHeader(int id)
        {
            var entity = await _context.SalesOrderHeaders.FindAsync(id);
            if (entity == null)
                return NotFound();

            _context.SalesOrderHeaders.Remove(entity);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("top-products")]
        public async Task<ActionResult<IEnumerable<TopProductDto>>> GetTopProducts()
        {
            var result = await _context.Set<TopProductDto>()
                .FromSqlRaw("EXEC Sp_TopProducts")
                .ToListAsync();

            return Ok(result);
        }


        // Métodos de SalesOrderDetailController renombrados
        [HttpGet("GetAllSalesOrderDetail")]
        public async Task<ActionResult<IEnumerable<SalesOrderDetail>>> GetAllSalesOrderDetail()
        {
            return await _context.SalesOrderDetails.ToListAsync();
        }

        [HttpGet("GetSalesOrderDetail/{salesOrderId}/{salesOrderDetailId}")]
        public async Task<ActionResult<SalesOrderDetail>> GetSalesOrderDetail(int salesOrderId, int salesOrderDetailId)
        {
            var entity = await _context.SalesOrderDetails.FindAsync(salesOrderId, salesOrderDetailId);
            if (entity == null)
                return NotFound();
            return entity;
        }

        [HttpPost("CreateSalesOrderDetail")]
        public async Task<ActionResult<SalesOrderDetail>> CreateSalesOrderDetail(SalesOrderDetail entity)
        {
            _context.SalesOrderDetails.Add(entity);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetSalesOrderDetail), new { salesOrderId = entity.SalesOrderId, salesOrderDetailId = entity.SalesOrderDetailId }, entity);
        }

        [HttpPut("UpdateSalesOrderDetail/{salesOrderId}/{salesOrderDetailId}")]
        public async Task<IActionResult> UpdateSalesOrderDetail(int salesOrderId, int salesOrderDetailId, SalesOrderDetail entity)
        {
            if (salesOrderId != entity.SalesOrderId || salesOrderDetailId != entity.SalesOrderDetailId)
                return BadRequest();

            _context.Entry(entity).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.SalesOrderDetails.AnyAsync(e => e.SalesOrderId == salesOrderId && e.SalesOrderDetailId == salesOrderDetailId))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        [HttpDelete("DeleteSalesOrderDetail/{salesOrderId}/{salesOrderDetailId}")]
        public async Task<IActionResult> DeleteSalesOrderDetail(int salesOrderId, int salesOrderDetailId)
        {
            var entity = await _context.SalesOrderDetails.FindAsync(salesOrderId, salesOrderDetailId);
            if (entity == null)
                return NotFound();

            _context.SalesOrderDetails.Remove(entity);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // Métodos de CustomerController renombrados
        [HttpGet("GetAllCustomer")]
        public async Task<ActionResult<IEnumerable<Customer>>> GetAllCustomer()
        {
            return await _context.Customers.ToListAsync();
        }

        [HttpGet("GetCustomer/{id}")]
        public async Task<ActionResult<Customer>> GetCustomer(int id)
        {
            var entity = await _context.Customers.FindAsync(id);
            if (entity == null)
                return NotFound();
            return entity;
        }

        [HttpPost("CreateCustomer")]
        public async Task<ActionResult<Customer>> CreateCustomer(Customer entity)
        {
            _context.Customers.Add(entity);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetCustomer), new { id = entity.CustomerId }, entity);
        }

        [HttpPut("UpdateCustomer/{id}")]
        public async Task<IActionResult> UpdateCustomer(int id, Customer entity)
        {
            if (id != entity.CustomerId)
                return BadRequest();

            _context.Entry(entity).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Customers.AnyAsync(e => e.CustomerId == id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        [HttpDelete("DeleteCustomer/{id}")]
        public async Task<IActionResult> DeleteCustomer(int id)
        {
            var entity = await _context.Customers.FindAsync(id);
            if (entity == null)
                return NotFound();

            _context.Customers.Remove(entity);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // Métodos de SalesPersonController renombrados
        [HttpGet("GetAllSalesPerson")]
        public async Task<ActionResult<IEnumerable<SalesPerson>>> GetAllSalesPerson()
        {
            return await _context.SalesPeople.ToListAsync();
        }

        [HttpGet("GetSalesPerson/{id}")]
        public async Task<ActionResult<SalesPerson>> GetSalesPerson(int id)
        {
            var entity = await _context.SalesPeople.FindAsync(id);
            if (entity == null)
                return NotFound();
            return entity;
        }

        [HttpPost("CreateSalesPerson")]
        public async Task<ActionResult<SalesPerson>> CreateSalesPerson(SalesPerson entity)
        {
            _context.SalesPeople.Add(entity);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetSalesPerson), new { id = entity.BusinessEntityId }, entity);
        }

        [HttpPut("UpdateSalesPerson/{id}")]
        public async Task<IActionResult> UpdateSalesPerson(int id, SalesPerson entity)
        {
            if (id != entity.BusinessEntityId)
                return BadRequest();

            _context.Entry(entity).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.SalesPeople.AnyAsync(e => e.BusinessEntityId == id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        [HttpDelete("DeleteSalesPerson/{id}")]
        public async Task<IActionResult> DeleteSalesPerson(int id)
        {
            var entity = await _context.SalesPeople.FindAsync(id);
            if (entity == null)
                return NotFound();

            _context.SalesPeople.Remove(entity);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // Consultas para la vista [Purchasing].[vOrderHeader]
        [HttpGet("GetAllOrderHeaderView")]
        public async Task<ActionResult<IEnumerable<VOrderHeader>>> GetAllOrderHeaderView()
        {
            return await _context.Set<VOrderHeader>().ToListAsync();
        }

        [HttpGet("GetOrderHeaderView/{purchaseOrderId}")]
        public async Task<ActionResult<IEnumerable<VOrderHeader>>> GetOrderHeaderView(int purchaseOrderId)
        {
            var result = await _context.Set<VOrderHeader>()
                .Where(v => v.PurchaseOrderID == purchaseOrderId)
                .ToListAsync();

            if (result == null || result.Count == 0)
                return NotFound();

            return result;
        }

        // Consultas para la vista [Purchasing].[vOrderDetail]
        [HttpGet("GetAllOrderDetailView")]
        public async Task<ActionResult<IEnumerable<VOrderDetail>>> GetAllOrderDetailView()
        {
            return await _context.Set<VOrderDetail>().ToListAsync();
        }

        [HttpGet("GetOrderDetailView/{purchaseOrderId}")]
        public async Task<ActionResult<IEnumerable<VOrderDetail>>> GetOrderDetailView(int purchaseOrderId)
        {
            List<VOrderDetail> result = await _context.Set<VOrderDetail>()
                    .Where(v => v.PurchaseOrderID == purchaseOrderId)
                    .ToListAsync();

            if (result == null || result.Count == 0)
                return NotFound();

            return result;
        }

    }
}