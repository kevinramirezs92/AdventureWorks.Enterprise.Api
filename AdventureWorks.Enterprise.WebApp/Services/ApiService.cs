using AdventureWorks.Enterprise.WebApp.Models;
using System.Net.Http;
using System.Net.Http.Json;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AdventureWorks.Enterprise.WebApp.Services
{
    /// <summary>
    /// Servicio para interactuar con la API de AdventureWorks. Proporciona métodos para obtener, crear, actualizar y eliminar entidades del sistema.
    /// </summary>
    public class ApiService
    {
        private readonly HttpClient _httpClient;

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="ApiService"/>.
        /// </summary>
        /// <param name="httpClient">Cliente HTTP utilizado para realizar las solicitudes a la API.</param>
        public ApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // EmployeesController

        /// <summary>
        /// Obtiene la lista de todos los empleados.
        /// </summary>
        /// <returns>Lista de empleados o null si no hay datos.</returns>
        public async Task<List<Employee>?> GetAllEmployeeAsync()
            => await _httpClient.GetFromJsonAsync<List<Employee>>("api/Employees/GetAllEmployee");

        /// <summary>
        /// Obtiene los datos de un empleado por su identificador.
        /// </summary>
        /// <param name="id">Identificador del empleado.</param>
        /// <returns>Empleado encontrado o null si no existe.</returns>
        public async Task<Employee?> GetEmployeeAsync(int id)
            => await _httpClient.GetFromJsonAsync<Employee>($"api/Employees/GetEmployee/{id}");

        /// <summary>
        /// Crea un nuevo empleado.
        /// </summary>
        /// <param name="employee">Datos del empleado a crear.</param>
        /// <returns>Empleado creado o null si falla la operación.</returns>
        public async Task<Employee?> CreateEmployeeAsync(Employee employee)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Employees/CreateEmployee", employee);
            return await response.Content.ReadFromJsonAsync<Employee>();
        }

        /// <summary>
        /// Actualiza los datos de un empleado existente.
        /// </summary>
        /// <param name="id">Identificador del empleado.</param>
        /// <param name="employee">Datos actualizados del empleado.</param>
        /// <returns>True si la actualización fue exitosa, false en caso contrario.</returns>
        public async Task<bool> UpdateEmployeeAsync(int id, Employee employee)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/Employees/UpdateEmployee/{id}", employee);
            return response.IsSuccessStatusCode;
        }

        /// <summary>
        /// Elimina un empleado por su identificador.
        /// </summary>
        /// <param name="id">Identificador del empleado.</param>
        /// <returns>True si la eliminación fue exitosa, false en caso contrario.</returns>
        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/Employees/DeleteEmployee/{id}");
            return response.IsSuccessStatusCode;
        }

        /// <summary>
        /// Obtiene la lista de empleados antiguos.
        /// </summary>
        /// <returns>Lista de empleados antiguos o null si no hay datos.</returns>
        public async Task<List<OldEmployeeDto>?> GetOldEmployeesAsync()
            => await _httpClient.GetFromJsonAsync<List<OldEmployeeDto>>("api/Employees/old-employees");

        // Department

        /// <summary>
        /// Obtiene la lista de todos los departamentos.
        /// </summary>
        /// <returns>Lista de departamentos o null si no hay datos.</returns>
        public async Task<List<Department>?> GetAllDepartmentAsync()
            => await _httpClient.GetFromJsonAsync<List<Department>>("api/Employees/GetAllDepartment");

        /// <summary>
        /// Obtiene los datos de un departamento por su identificador.
        /// </summary>
        /// <param name="id">Identificador del departamento.</param>
        /// <returns>Departamento encontrado o null si no existe.</returns>
        public async Task<Department?> GetDepartmentAsync(short id)
            => await _httpClient.GetFromJsonAsync<Department>($"api/Employees/GetDepartment/{id}");

        /// <summary>
        /// Crea un nuevo departamento.
        /// </summary>
        /// <param name="department">Datos del departamento a crear.</param>
        /// <returns>Departamento creado o null si falla la operación.</returns>
        public async Task<Department?> CreateDepartmentAsync(Department department)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Employees/CreateDepartment", department);
            return await response.Content.ReadFromJsonAsync<Department>();
        }

        /// <summary>
        /// Actualiza los datos de un departamento existente.
        /// </summary>
        /// <param name="id">Identificador del departamento.</param>
        /// <param name="department">Datos actualizados del departamento.</param>
        /// <returns>True si la actualización fue exitosa, false en caso contrario.</returns>
        public async Task<bool> UpdateDepartmentAsync(short id, Department department)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/Employees/UpdateDepartment/{id}", department);
            return response.IsSuccessStatusCode;
        }

        /// <summary>
        /// Elimina un departamento por su identificador.
        /// </summary>
        /// <param name="id">Identificador del departamento.</param>
        /// <returns>True si la eliminación fue exitosa, false en caso contrario.</returns>
        public async Task<bool> DeleteDepartmentAsync(short id)
        {
            var response = await _httpClient.DeleteAsync($"api/Employees/DeleteDepartment/{id}");
            return response.IsSuccessStatusCode;
        }

        // EmployeeDepartmentHistory

        /// <summary>
        /// Obtiene la lista de todos los historiales de departamentos de empleados.
        /// </summary>
        /// <returns>Lista de historiales o null si no hay datos.</returns>
        public async Task<List<EmployeeDepartmentHistory>?> GetAllEmployeeDepartmentHistoryAsync()
            => await _httpClient.GetFromJsonAsync<List<EmployeeDepartmentHistory>>("api/Employees/GetAllEmployeeDepartmentHistory");

        /// <summary>
        /// Obtiene el historial de departamento de un empleado por sus identificadores.
        /// </summary>
        /// <param name="businessEntityId">Identificador de la entidad de negocio (empleado).</param>
        /// <param name="departmentId">Identificador del departamento.</param>
        /// <param name="shiftId">Identificador del turno.</param>
        /// <param name="startDate">Fecha de inicio del historial.</param>
        /// <returns>Historial encontrado o null si no existe.</returns>
        public async Task<EmployeeDepartmentHistory?> GetEmployeeDepartmentHistoryAsync(int businessEntityId, short departmentId, byte shiftId, string startDate)
            => await _httpClient.GetFromJsonAsync<EmployeeDepartmentHistory>(
                $"api/Employees/GetEmployeeDepartmentHistory/{businessEntityId}/{departmentId}/{shiftId}/{startDate}");

        /// <summary>
        /// Crea un nuevo historial de departamento para un empleado.
        /// </summary>
        /// <param name="entity">Datos del historial a crear.</param>
        /// <returns>Historial creado o null si falla la operación.</returns>
        public async Task<EmployeeDepartmentHistory?> CreateEmployeeDepartmentHistoryAsync(EmployeeDepartmentHistory entity)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Employees/CreateEmployeeDepartmentHistory", entity);
            return await response.Content.ReadFromJsonAsync<EmployeeDepartmentHistory>();
        }

        /// <summary>
        /// Actualiza un historial de departamento de un empleado.
        /// </summary>
        /// <param name="businessEntityId">Identificador de la entidad de negocio (empleado).</param>
        /// <param name="departmentId">Identificador del departamento.</param>
        /// <param name="shiftId">Identificador del turno.</param>
        /// <param name="startDate">Fecha de inicio del historial.</param>
        /// <param name="entity">Datos actualizados del historial.</param>
        /// <returns>True si la actualización fue exitosa, false en caso contrario.</returns>
        public async Task<bool> UpdateEmployeeDepartmentHistoryAsync(int businessEntityId, short departmentId, byte shiftId, string startDate, EmployeeDepartmentHistory entity)
        {
            var response = await _httpClient.PutAsJsonAsync(
                $"api/Employees/UpdateEmployeeDepartmentHistory/{businessEntityId}/{departmentId}/{shiftId}/{startDate}", entity);
            return response.IsSuccessStatusCode;
        }

        /// <summary>
        /// Elimina un historial de departamento de un empleado.
        /// </summary>
        /// <param name="businessEntityId">Identificador de la entidad de negocio (empleado).</param>
        /// <param name="departmentId">Identificador del departamento.</param>
        /// <param name="shiftId">Identificador del turno.</param>
        /// <param name="startDate">Fecha de inicio del historial.</param>
        /// <returns>True si la eliminación fue exitosa, false en caso contrario.</returns>
        public async Task<bool> DeleteEmployeeDepartmentHistoryAsync(int businessEntityId, short departmentId, byte shiftId, string startDate)
        {
            var response = await _httpClient.DeleteAsync(
                $"api/Employees/DeleteEmployeeDepartmentHistory/{businessEntityId}/{departmentId}/{shiftId}/{startDate}");
            return response.IsSuccessStatusCode;
        }

        // OrdersController - SalesOrderHeader

        /// <summary>
        /// Obtiene la lista de todas las cabeceras de órdenes de venta.
        /// </summary>
        /// <returns>Lista de cabeceras de órdenes de venta o null si no hay datos.</returns>
        public async Task<List<SalesOrderHeader>?> GetAllSalesOrderHeaderAsync()
            => await _httpClient.GetFromJsonAsync<List<SalesOrderHeader>>("api/Orders/GetAllSalesOrderHeader");

        /// <summary>
        /// Obtiene los datos de una cabecera de orden de venta por su identificador.
        /// </summary>
        /// <param name="id">Identificador de la orden de venta.</param>
        /// <returns>Cabecera encontrada o null si no existe.</returns>
        public async Task<SalesOrderHeader?> GetSalesOrderHeaderAsync(int id)
            => await _httpClient.GetFromJsonAsync<SalesOrderHeader>($"api/Orders/GetSalesOrderHeader/{id}");

        /// <summary>
        /// Crea una nueva cabecera de orden de venta.
        /// </summary>
        /// <param name="entity">Datos de la cabecera a crear.</param>
        /// <returns>Cabecera creada o null si falla la operación.</returns>
        public async Task<SalesOrderHeader?> CreateSalesOrderHeaderAsync(SalesOrderHeader entity)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Orders/CreateSalesOrderHeader", entity);
            return await response.Content.ReadFromJsonAsync<SalesOrderHeader>();
        }

        /// <summary>
        /// Actualiza una cabecera de orden de venta existente.
        /// </summary>
        /// <param name="id">Identificador de la orden de venta.</param>
        /// <param name="entity">Datos actualizados de la cabecera.</param>
        /// <returns>True si la actualización fue exitosa, false en caso contrario.</returns>
        public async Task<bool> UpdateSalesOrderHeaderAsync(int id, SalesOrderHeader entity)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/Orders/UpdateSalesOrderHeader/{id}", entity);
            return response.IsSuccessStatusCode;
        }

        /// <summary>
        /// Elimina una cabecera de orden de venta por su identificador.
        /// </summary>
        /// <param name="id">Identificador de la orden de venta.</param>
        /// <returns>True si la eliminación fue exitosa, false en caso contrario.</returns>
        public async Task<bool> DeleteSalesOrderHeaderAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/Orders/DeleteSalesOrderHeader/{id}");
            return response.IsSuccessStatusCode;
        }

        /// <summary>
        /// Obtiene la lista de productos destacados por ventas.
        /// </summary>
        /// <returns>Lista de productos destacados o null si no hay datos.</returns>
        public async Task<List<TopProductDto>?> GetTopProductsAsync()
            => await _httpClient.GetFromJsonAsync<List<TopProductDto>>("api/Orders/top-products");

        // OrdersController - SalesOrderDetail

        /// <summary>
        /// Obtiene la lista de todos los detalles de órdenes de venta.
        /// </summary>
        /// <returns>Lista de detalles de órdenes de venta o null si no hay datos.</returns>
        public async Task<List<SalesOrderDetail>?> GetAllSalesOrderDetailAsync()
            => await _httpClient.GetFromJsonAsync<List<SalesOrderDetail>>("api/Orders/GetAllSalesOrderDetail");

        /// <summary>
        /// Obtiene los datos de un detalle de orden de venta por sus identificadores.
        /// </summary>
        /// <param name="salesOrderId">Identificador de la orden de venta.</param>
        /// <param name="salesOrderDetailId">Identificador del detalle de la orden de venta.</param>
        /// <returns>Detalle encontrado o null si no existe.</returns>
        public async Task<SalesOrderDetail?> GetSalesOrderDetailAsync(int salesOrderId, int salesOrderDetailId)
            => await _httpClient.GetFromJsonAsync<SalesOrderDetail>($"api/Orders/GetSalesOrderDetail/{salesOrderId}/{salesOrderDetailId}");

        /// <summary>
        /// Crea un nuevo detalle de orden de venta.
        /// </summary>
        /// <param name="entity">Datos del detalle a crear.</param>
        /// <returns>Detalle creado o null si falla la operación.</returns>
        public async Task<SalesOrderDetail?> CreateSalesOrderDetailAsync(SalesOrderDetail entity)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Orders/CreateSalesOrderDetail", entity);
            return await response.Content.ReadFromJsonAsync<SalesOrderDetail>();
        }

        /// <summary>
        /// Actualiza un detalle de orden de venta existente.
        /// </summary>
        /// <param name="salesOrderId">Identificador de la orden de venta.</param>
        /// <param name="salesOrderDetailId">Identificador del detalle de la orden de venta.</param>
        /// <param name="entity">Datos actualizados del detalle.</param>
        /// <returns>True si la actualización fue exitosa, false en caso contrario.</returns>
        public async Task<bool> UpdateSalesOrderDetailAsync(int salesOrderId, int salesOrderDetailId, SalesOrderDetail entity)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/Orders/UpdateSalesOrderDetail/{salesOrderId}/{salesOrderDetailId}", entity);
            return response.IsSuccessStatusCode;
        }

        /// <summary>
        /// Elimina un detalle de orden de venta por sus identificadores.
        /// </summary>
        /// <param name="salesOrderId">Identificador de la orden de venta.</param>
        /// <param name="salesOrderDetailId">Identificador del detalle de la orden de venta.</param>
        /// <returns>True si la eliminación fue exitosa, false en caso contrario.</returns>
        public async Task<bool> DeleteSalesOrderDetailAsync(int salesOrderId, int salesOrderDetailId)
        {
            var response = await _httpClient.DeleteAsync($"api/Orders/DeleteSalesOrderDetail/{salesOrderId}/{salesOrderDetailId}");
            return response.IsSuccessStatusCode;
        }

        // OrdersController - Customer

        /// <summary>
        /// Obtiene la lista de todos los clientes.
        /// </summary>
        /// <returns>Lista de clientes o null si no hay datos.</returns>
        public async Task<List<Customer>?> GetAllCustomerAsync()
            => await _httpClient.GetFromJsonAsync<List<Customer>>("api/Orders/GetAllCustomer");

        /// <summary>
        /// Obtiene los datos de un cliente por su identificador.
        /// </summary>
        /// <param name="id">Identificador del cliente.</param>
        /// <returns>Cliente encontrado o null si no existe.</returns>
        public async Task<Customer?> GetCustomerAsync(int id)
            => await _httpClient.GetFromJsonAsync<Customer>($"api/Orders/GetCustomer/{id}");

        /// <summary>
        /// Crea un nuevo cliente.
        /// </summary>
        /// <param name="entity">Datos del cliente a crear.</param>
        /// <returns>Cliente creado o null si falla la operación.</returns>
        public async Task<Customer?> CreateCustomerAsync(Customer entity)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Orders/CreateCustomer", entity);
            return await response.Content.ReadFromJsonAsync<Customer>();
        }

        /// <summary>
        /// Actualiza los datos de un cliente existente.
        /// </summary>
        /// <param name="id">Identificador del cliente.</param>
        /// <param name="entity">Datos actualizados del cliente.</param>
        /// <returns>True si la actualización fue exitosa, false en caso contrario.</returns>
        public async Task<bool> UpdateCustomerAsync(int id, Customer entity)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/Orders/UpdateCustomer/{id}", entity);
            return response.IsSuccessStatusCode;
        }

        /// <summary>
        /// Elimina un cliente por su identificador.
        /// </summary>
        /// <param name="id">Identificador del cliente.</param>
        /// <returns>True si la eliminación fue exitosa, false en caso contrario.</returns>
        public async Task<bool> DeleteCustomerAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/Orders/DeleteCustomer/{id}");
            return response.IsSuccessStatusCode;
        }

        // OrdersController - SalesPerson

        /// <summary>
        /// Obtiene la lista de todos los vendedores.
        /// </summary>
        /// <returns>Lista de vendedores o null si no hay datos.</returns>
        public async Task<List<SalesPerson>?> GetAllSalesPersonAsync()
            => await _httpClient.GetFromJsonAsync<List<SalesPerson>>("api/Orders/GetAllSalesPerson");

        /// <summary>
        /// Obtiene los datos de un vendedor por su identificador.
        /// </summary>
        /// <param name="id">Identificador del vendedor.</param>
        /// <returns>Vendedor encontrado o null si no existe.</returns>
        public async Task<SalesPerson?> GetSalesPersonAsync(int id)
            => await _httpClient.GetFromJsonAsync<SalesPerson>($"api/Orders/GetSalesPerson/{id}");

        /// <summary>
        /// Crea un nuevo vendedor.
        /// </summary>
        /// <param name="entity">Datos del vendedor a crear.</param>
        /// <returns>Vendedor creado o null si falla la operación.</returns>
        public async Task<SalesPerson?> CreateSalesPersonAsync(SalesPerson entity)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Orders/CreateSalesPerson", entity);
            return await response.Content.ReadFromJsonAsync<SalesPerson>();
        }

        /// <summary>
        /// Actualiza los datos de un vendedor existente.
        /// </summary>
        /// <param name="id">Identificador del vendedor.</param>
        /// <param name="entity">Datos actualizados del vendedor.</param>
        /// <returns>True si la actualización fue exitosa, false en caso contrario.</returns>
        public async Task<bool> UpdateSalesPersonAsync(int id, SalesPerson entity)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/Orders/UpdateSalesPerson/{id}", entity);
            return response.IsSuccessStatusCode;
        }

        /// <summary>
        /// Elimina un vendedor por su identificador.
        /// </summary>
        /// <param name="id">Identificador del vendedor.</param>
        /// <returns>True si la eliminación fue exitosa, false en caso contrario.</returns>
        public async Task<bool> DeleteSalesPersonAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/Orders/DeleteSalesPerson/{id}");
            return response.IsSuccessStatusCode;
        }

        // ProductsController - Product

        /// <summary>
        /// Obtiene la lista de todos los productos.
        /// </summary>
        /// <returns>Lista de productos o null si no hay datos.</returns>
        public async Task<List<Product>?> GetAllProductAsync()
            => await _httpClient.GetFromJsonAsync<List<Product>>("api/Products/GetAllProduct");

        /// <summary>
        /// Obtiene los datos de un producto por su identificador.
        /// </summary>
        /// <param name="id">Identificador del producto.</param>
        /// <returns>Producto encontrado o null si no existe.</returns>
        public async Task<Product?> GetProductAsync(int id)
            => await _httpClient.GetFromJsonAsync<Product>($"api/Products/GetProduct/{id}");

        /// <summary>
        /// Crea un nuevo producto.
        /// </summary>
        /// <param name="entity">Datos del producto a crear.</param>
        /// <returns>Producto creado o null si falla la operación.</returns>
        public async Task<Product?> CreateProductAsync(Product entity)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Products/CreateProduct", entity);
            return await response.Content.ReadFromJsonAsync<Product>();
        }

        /// <summary>
        /// Actualiza los datos de un producto existente.
        /// </summary>
        /// <param name="id">Identificador del producto.</param>
        /// <param name="entity">Datos actualizados del producto.</param>
        /// <returns>True si la actualización fue exitosa, false en caso contrario.</returns>
        public async Task<bool> UpdateProductAsync(int id, Product entity)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/Products/UpdateProduct/{id}", entity);
            return response.IsSuccessStatusCode;
        }

        /// <summary>
        /// Elimina un producto por su identificador.
        /// </summary>
        /// <param name="id">Identificador del producto.</param>
        /// <returns>True si la eliminación fue exitosa, false en caso contrario.</returns>
        public async Task<bool> DeleteProductAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/Products/DeleteProduct/{id}");
            return response.IsSuccessStatusCode;
        }

        // ProductsController - ProductInventory

        /// <summary>
        /// Obtiene la lista de todos los inventarios de productos.
        /// </summary>
        /// <returns>Lista de inventarios o null si no hay datos.</returns>
        public async Task<List<ProductInventory>?> GetAllProductInventoryAsync()
            => await _httpClient.GetFromJsonAsync<List<ProductInventory>>("api/Products/GetAllProductInventory");

        /// <summary>
        /// Obtiene los datos de inventario de un producto por sus identificadores.
        /// </summary>
        /// <param name="productId">Identificador del producto.</param>
        /// <param name="locationId">Identificador de la ubicación.</param>
        /// <returns>Inventario encontrado o null si no existe.</returns>
        public async Task<ProductInventory?> GetProductInventoryAsync(int productId, short locationId)
            => await _httpClient.GetFromJsonAsync<ProductInventory>($"api/Products/GetProductInventory/{productId}/{locationId}");

        /// <summary>
        /// Crea un nuevo inventario de producto.
        /// </summary>
        /// <param name="entity">Datos del inventario a crear.</param>
        /// <returns>Inventario creado o null si falla la operación.</returns>
        public async Task<ProductInventory?> CreateProductInventoryAsync(ProductInventory entity)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Products/CreateProductInventory", entity);
            return await response.Content.ReadFromJsonAsync<ProductInventory>();
        }

        /// <summary>
        /// Actualiza los datos de un inventario de producto existente.
        /// </summary>
        /// <param name="productId">Identificador del producto.</param>
        /// <param name="locationId">Identificador de la ubicación.</param>
        /// <param name="entity">Datos actualizados del inventario.</param>
        /// <returns>True si la actualización fue exitosa, false en caso contrario.</returns>
        public async Task<bool> UpdateProductInventoryAsync(int productId, short locationId, ProductInventory entity)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/Products/UpdateProductInventory/{productId}/{locationId}", entity);
            return response.IsSuccessStatusCode;
        }

        /// <summary>
        /// Elimina un inventario de producto por sus identificadores.
        /// </summary>
        /// <param name="productId">Identificador del producto.</param>
        /// <param name="locationId">Identificador de la ubicación.</param>
        /// <returns>True si la eliminación fue exitosa, false en caso contrario.</returns>
        public async Task<bool> DeleteProductInventoryAsync(int productId, short locationId)
        {
            var response = await _httpClient.DeleteAsync($"api/Products/DeleteProductInventory/{productId}/{locationId}");
            return response.IsSuccessStatusCode;
        }

        /// <summary>
        /// Obtiene la lista de productos con inventario bajo según el umbral especificado.
        /// </summary>
        /// <param name="threshold">Umbral de cantidad para considerar inventario bajo (por defecto 10).</param>
        /// <returns>Lista de productos con inventario bajo o null si no hay datos.</returns>
        public async Task<List<LowInventoryDto>?> GetLowInventoryAsync(int threshold = 10)
            => await _httpClient.GetFromJsonAsync<List<LowInventoryDto>?>($"api/Products/GetLowInventory/{threshold}");

        // ProductsController - WorkOrder

        /// <summary>
        /// Obtiene la lista de todas las órdenes de trabajo.
        /// </summary>
        /// <returns>Lista de órdenes de trabajo o null si no hay datos.</returns>
        public async Task<List<WorkOrder>?> GetAllWorkOrderAsync()
            => await _httpClient.GetFromJsonAsync<List<WorkOrder>>("api/Products/GetAllWorkOrder");

        /// <summary>
        /// Obtiene los datos de una orden de trabajo por su identificador.
        /// </summary>
        /// <param name="id">Identificador de la orden de trabajo.</param>
        /// <returns>Orden de trabajo encontrada o null si no existe.</returns>
        public async Task<WorkOrder?> GetWorkOrderAsync(int id)
            => await _httpClient.GetFromJsonAsync<WorkOrder>($"api/Products/GetWorkOrder/{id}");

        /// <summary>
        /// Crea una nueva orden de trabajo.
        /// </summary>
        /// <param name="entity">Datos de la orden de trabajo a crear.</param>
        /// <returns>Orden de trabajo creada o null si falla la operación.</returns>
        public async Task<WorkOrder?> CreateWorkOrderAsync(WorkOrder entity)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Products/CreateWorkOrder", entity);
            return await response.Content.ReadFromJsonAsync<WorkOrder>();
        }

        /// <summary>
        /// Actualiza los datos de una orden de trabajo existente.
        /// </summary>
        /// <param name="id">Identificador de la orden de trabajo.</param>
        /// <param name="entity">Datos actualizados de la orden de trabajo.</param>
        /// <returns>True si la actualización fue exitosa, false en caso contrario.</returns>
        public async Task<bool> UpdateWorkOrderAsync(int id, WorkOrder entity)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/Products/UpdateWorkOrder/{id}", entity);
            return response.IsSuccessStatusCode;
        }

        /// <summary>
        /// Elimina una orden de trabajo por su identificador.
        /// </summary>
        /// <param name="id">Identificador de la orden de trabajo.</param>
        /// <returns>True si la eliminación fue exitosa, false en caso contrario.</returns>
        public async Task<bool> DeleteWorkOrderAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/Products/DeleteWorkOrder/{id}");
            return response.IsSuccessStatusCode;
        }

        // ProductsController - ProductSubcategory

        /// <summary>
        /// Obtiene la lista de todas las subcategorías de productos.
        /// </summary>
        /// <returns>Lista de subcategorías o null si no hay datos.</returns>
        public async Task<List<ProductSubcategory>?> GetAllProductSubcategoryAsync()
            => await _httpClient.GetFromJsonAsync<List<ProductSubcategory>>("api/Products/GetAllProductSubcategory");

        /// <summary>
        /// Obtiene los datos de una subcategoría de producto por su identificador.
        /// </summary>
        /// <param name="id">Identificador de la subcategoría.</param>
        /// <returns>Subcategoría encontrada o null si no existe.</returns>
        public async Task<ProductSubcategory?> GetProductSubcategoryAsync(int id)
            => await _httpClient.GetFromJsonAsync<ProductSubcategory>($"api/Products/GetProductSubcategory/{id}");

        /// <summary>
        /// Crea una nueva subcategoría de producto.
        /// </summary>
        /// <param name="entity">Datos de la subcategoría a crear.</param>
        /// <returns>Subcategoría creada o null si falla la operación.</returns>
        public async Task<ProductSubcategory?> CreateProductSubcategoryAsync(ProductSubcategory entity)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Products/CreateProductSubcategory", entity);
            return await response.Content.ReadFromJsonAsync<ProductSubcategory>();
        }

        /// <summary>
        /// Actualiza los datos de una subcategoría de producto existente.
        /// </summary>
        /// <param name="id">Identificador de la subcategoría.</param>
        /// <param name="entity">Datos actualizados de la subcategoría.</param>
        /// <returns>True si la actualización fue exitosa, false en caso contrario.</returns>
        public async Task<bool> UpdateProductSubcategoryAsync(int id, ProductSubcategory entity)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/Products/UpdateProductSubcategory/{id}", entity);
            return response.IsSuccessStatusCode;
        }

        /// <summary>
        /// Elimina una subcategoría de producto por su identificador.
        /// </summary>
        /// <param name="id">Identificador de la subcategoría.</param>
        /// <returns>True si la eliminación fue exitosa, false en caso contrario.</returns>
        public async Task<bool> DeleteProductSubcategoryAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/Products/DeleteProductSubcategory/{id}");
            return response.IsSuccessStatusCode;
        }

        // Vistas: VEmployee

        /// <summary>
        /// Obtiene la lista de empleados desde la vista VEmployee.
        /// </summary>
        /// <returns>Lista de empleados o null si no hay datos.</returns>
        public async Task<List<VEmployeeDto>?> GetAllEmployeeViewAsync()
            => await _httpClient.GetFromJsonAsync<List<VEmployeeDto>?>("api/Employees/GetAllEmployeeView");

        /// <summary>
        /// Obtiene la lista de empleados desde la vista VEmployee filtrando por entidad de negocio.
        /// </summary>
        /// <param name="businessEntityId">Identificador de la entidad de negocio.</param>
        /// <returns>Lista de empleados filtrados o null si no hay datos.</returns>
        public async Task<List<VEmployeeDto>?> GetAllEmployeeViewAsync(int businessEntityId)
             => await _httpClient.GetFromJsonAsync<List<VEmployeeDto>>($"api/Employees/GetAllEmployeeView/{businessEntityId}");

        // Vistas: vEmployeeDepartment

        /// <summary>
        /// Obtiene la lista de empleados y sus departamentos desde la vista vEmployeeDepartment.
        /// </summary>
        /// <returns>Lista de empleados y departamentos o null si no hay datos.</returns>
        public async Task<List<VEmployeeDepartmentDto>?> GetAllEmployeeDepartmentViewAsync()
            => await _httpClient.GetFromJsonAsync<List<VEmployeeDepartmentDto>>("api/Employees/GetAllEmployeeDepartmentView");

        /// <summary>
        /// Obtiene la lista de empleados y sus departamentos filtrando por entidad de negocio.
        /// </summary>
        /// <param name="businessEntityId">Identificador de la entidad de negocio.</param>
        /// <returns>Lista de empleados y departamentos filtrados o null si no hay datos.</returns>
        public async Task<List<VEmployeeDepartmentDto>?> GetEmployeeDepartmentViewAsync(int businessEntityId)
            => await _httpClient.GetFromJsonAsync<List<VEmployeeDepartmentDto>>($"api/Employees/GetAllEmployeeDepartmentView/{businessEntityId}");

        // Vistas: vEmployeeDepartmentHistory

        /// <summary>
        /// Obtiene la lista de historiales de departamento de empleados desde la vista vEmployeeDepartmentHistory.
        /// </summary>
        /// <returns>Lista de historiales o null si no hay datos.</returns>
        public async Task<List<VEmployeeDepartmentHistoryDto>?> GetAllEmployeeDepartmentHistoryViewAsync()
            => await _httpClient.GetFromJsonAsync<List<VEmployeeDepartmentHistoryDto>>("api/Employees/GetEmployeeDepartmentHistoryView");

        /// <summary>
        /// Obtiene la lista de historiales de departamento de empleados filtrando por entidad de negocio.
        /// </summary>
        /// <param name="businessEntityId">Identificador de la entidad de negocio.</param>
        /// <returns>Lista de historiales filtrados o null si no hay datos.</returns>
        public async Task<List<VEmployeeDepartmentHistoryDto>?> GetEmployeeDepartmentHistoryViewAsync(int businessEntityId)
            => await _httpClient.GetFromJsonAsync<List<VEmployeeDepartmentHistoryDto>?>($"api/Employees/GetEmployeeDepartmentHistoryView/{businessEntityId}");

        // Vistas: vOrderHeader

        /// <summary>
        /// Obtiene la lista de encabezados de órdenes de compra desde la vista vOrderHeader.
        /// </summary>
        /// <returns>Lista de encabezados o null si no hay datos.</returns>
        public async Task<List<VOrderHeaderDto>?> GetAllOrderHeaderViewAsync()
           => await _httpClient.GetFromJsonAsync<List<VOrderHeaderDto>>("api/Orders/GetAllOrderHeaderView");

        /// <summary>
        /// Obtiene la lista de encabezados de órdenes de compra filtrando por identificador de orden.
        /// </summary>
        /// <param name="purchaseOrderID">Identificador de la orden de compra.</param>
        /// <returns>Lista de encabezados filtrados o null si no hay datos.</returns>
        public async Task<List<VOrderHeaderDto>?> GetAllOrderHeaderViewAsync(int purchaseOrderID)
           => await _httpClient.GetFromJsonAsync<List<VOrderHeaderDto>>($"api/Orders/GetAllOrderHeaderView/{purchaseOrderID}");

        // Vistas: vOrderDetail

        /// <summary>
        /// Obtiene la lista de detalles de órdenes de compra desde la vista vOrderDetail.
        /// </summary>
        /// <returns>Lista de detalles o null si no hay datos.</returns>
        public async Task<List<VOrderDetailDto>?> GetAllOrderDetailViewAsync()
           => await _httpClient.GetFromJsonAsync<List<VOrderDetailDto>>("api/Orders/GetAllOrderDetailView");

        /// <summary>
        /// Obtiene la lista de detalles de órdenes de compra filtrando por identificador de orden.
        /// </summary>
        /// <param name="purchaseOrderID">Identificador de la orden de compra.</param>
        /// <returns>Lista de detalles filtrados o null si no hay datos.</returns>
        public async Task<List<VOrderDetailDto>?> GetAllOrderDetailViewAsync(int purchaseOrderID)
           => await _httpClient.GetFromJsonAsync<List<VOrderDetailDto>>($"api/Orders/GetOrderDetailView/{purchaseOrderID}");

        // Vistas: vProductList

        /// <summary>
        /// Obtiene la lista de productos desde la vista vProductList.
        /// </summary>
        /// <returns>Lista de productos o null si no hay datos.</returns>
        public async Task<List<VProductListDto>?> GetAllProductListViewAsync()
            => await _httpClient.GetFromJsonAsync<List<VProductListDto>>("api/Products/GetAllProductListView");

        /// <summary>
        /// Obtiene los datos de un producto desde la vista vProductList por su identificador.
        /// </summary>
        /// <param name="productId">Identificador del producto.</param>
        /// <returns>Producto encontrado o null si no existe.</returns>
        public async Task<VProductListDto?> GetProductListViewAsync(int productId)
            => await _httpClient.GetFromJsonAsync<VProductListDto>($"api/Products/GetAllProductListView/{productId}");
    }
}