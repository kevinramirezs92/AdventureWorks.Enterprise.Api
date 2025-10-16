using AdventureWorks.Enterprise.Api.Model;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.Enterprise.Api.Data
{
    /// <summary>
    /// Contexto de base de datos principal para la aplicación AdventureWorks.
    /// Proporciona acceso a las entidades y vistas del modelo de datos.
    /// </summary>
    public class AdventureWorksDbContext : DbContext
    {
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="AdventureWorksDbContext"/>.
        /// </summary>
        /// <param name="options">Opciones de configuración para el contexto.</param>
        public AdventureWorksDbContext(DbContextOptions<AdventureWorksDbContext> options)
            : base(options)
        {
        }

        /// <summary>
        /// Tabla de empleados.
        /// </summary>
        public DbSet<Employee> Employees { get; set; } = null!;

        /// <summary>
        /// Tabla de departamentos.
        /// </summary>
        public DbSet<Department> Departments { get; set; } = null!;

        /// <summary>
        /// Tabla de historial de departamentos de empleados.
        /// </summary>
        public DbSet<EmployeeDepartmentHistory> EmployeeDepartmentHistories { get; set; } = null!;

        /// <summary>
        /// Tabla de encabezados de órdenes de venta.
        /// </summary>
        public DbSet<SalesOrderHeader> SalesOrderHeaders { get; set; } = null!;

        /// <summary>
        /// Tabla de detalles de órdenes de venta.
        /// </summary>
        public DbSet<SalesOrderDetail> SalesOrderDetails { get; set; } = null!;

        /// <summary>
        /// Tabla de clientes.
        /// </summary>
        public DbSet<Customer> Customers { get; set; } = null!;

        /// <summary>
        /// Tabla de vendedores.
        /// </summary>
        public DbSet<SalesPerson> SalesPeople { get; set; } = null!;

        /// <summary>
        /// Tabla de productos.
        /// </summary>
        public DbSet<Product> Products { get; set; } = null!;

        /// <summary>
        /// Tabla de inventario de productos.
        /// </summary>
        public DbSet<ProductInventory> ProductInventories { get; set; } = null!;

        /// <summary>
        /// Tabla de órdenes de trabajo.
        /// </summary>
        public DbSet<WorkOrder> WorkOrders { get; set; } = null!;

        /// <summary>
        /// Tabla de subcategorías de productos.
        /// </summary>
        public DbSet<ProductSubcategory> ProductSubcategories { get; set; } = null!;

        // Vistas

        /// <summary>
        /// Vista de departamentos de empleados.
        /// </summary>
        public DbSet<VEmployeeDepartment> VEmployeeDepartments { get; set; } = null!;

        /// <summary>
        /// Vista de historial de departamentos de empleados.
        /// </summary>
        public DbSet<VEmployeeDepartmentHistory> VEmployeeDepartmentHistories { get; set; } = null!;

        /// <summary>
        /// Vista de empleados.
        /// </summary>
        public DbSet<VEmployee> VEmployees { get; set; } = null!;

        /// <summary>
        /// Vista de encabezados de órdenes.
        /// </summary>
        public DbSet<VOrderHeader> VOrderHeaders { get; set; } = null!;

        /// <summary>
        /// Vista de detalles de órdenes.
        /// </summary>
        public DbSet<VOrderDetail> VOrderDetails { get; set; } = null!;

        /// <summary>
        /// Vista de lista de productos.
        /// </summary>
        public DbSet<VProductList> VProductLists { get; set; } = null!;

        /// <summary>
        /// Configura el modelo de datos y las relaciones entre entidades.
        /// </summary>
        /// <param name="modelBuilder">Constructor de modelos de Entity Framework.</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Claves compuestas para entidades
            modelBuilder.Entity<EmployeeDepartmentHistory>()
                .HasKey(e => new { e.BusinessEntityId, e.DepartmentId, e.ShiftId, e.StartDate });
            modelBuilder.Entity<ProductInventory>()
                .HasKey(e => new { e.ProductId, e.LocationId });
            modelBuilder.Entity<SalesOrderDetail>()
                .HasKey(e => new { e.SalesOrderId, e.SalesOrderDetailId });

            // Configuración para las vistas
            modelBuilder.Entity<VEmployeeDepartment>().HasNoKey().ToView("vEmployeeDepartment", "HumanResources");
            modelBuilder.Entity<VEmployeeDepartmentHistory>().HasNoKey().ToView("vEmployeeDepartmentHistory", "HumanResources");
            modelBuilder.Entity<VEmployee>().HasNoKey().ToView("vEmployee", "HumanResources");
            modelBuilder.Entity<VOrderHeader>().HasNoKey().ToView("vOrderHeader", "Purchasing");
            modelBuilder.Entity<VOrderDetail>().HasNoKey().ToView("vOrderDetail", "Purchasing");
            modelBuilder.Entity<VProductList>().HasNoKey().ToView("vProductList", "Production");
            modelBuilder.Entity<LowInventoryDto>().HasNoKey();
        }
    }
}