# Documentación Técnica Completa: Arquitectura de AdventureWorks.Enterprise.Api

---

## 1. Introducción

AdventureWorks.Enterprise.Api es una API RESTful desarrollada con ASP.NET Core (.NET 8) y Entity Framework Core. Su propósito es exponer los datos y operaciones del modelo AdventureWorks, permitiendo la gestión de empleados, productos, órdenes, clientes y otros recursos empresariales. La API está diseñada para ser consumida por aplicaciones modernas como Blazor WebAssembly, garantizando seguridad, escalabilidad y buenas prácticas de desarrollo.

---

## 2. Estructura General del Proyecto

- **Controllers/**: Controladores que exponen los endpoints HTTP para cada entidad y vista.
- **Data/**: Modelos de entidades que representan las tablas de la base de datos.
- **Model/**: DTOs y modelos auxiliares para vistas y procedimientos almacenados.
- **Middleware/**: Lógica transversal como validación de API Key.
- **Program.cs**: Configuración de servicios, pipeline y arranque de la aplicación.

---

## 3. DbContext y Modelos

### AdventureWorksDbContext

Clase principal para el acceso a datos. Expone los DbSet para cada entidad y vista, y configura las claves primarias y vistas en `OnModelCreating`.

#### Entidades Principales

- **Employee**: Empleados de la empresa.
- **Department**: Departamentos.
- **EmployeeDepartmentHistory**: Historial de asignaciones de empleados.
- **SalesOrderHeader / SalesOrderDetail**: Encabezados y detalles de órdenes de venta.
- **Customer**: Clientes.
- **SalesPerson**: Vendedores.
- **Product**: Productos.
- **ProductInventory**: Inventario de productos.
- **WorkOrder**: Órdenes de trabajo.
- **ProductSubcategory**: Subcategorías de productos.

#### Vistas

- **VEmployeeDepartment, VEmployeeDepartmentHistory, VEmployee**: Vistas de empleados y departamentos.
- **VOrderHeader, VOrderDetail**: Vistas de órdenes de compra.
- **VProductList**: Vista de productos.

#### DTOs

- **LowInventoryDto**: Productos con inventario bajo.
- **TopProductDto**: Productos más vendidos (no incluido en el contexto, pero referenciado en controladores).
- Otros DTOs para vistas y procedimientos almacenados.

---

## 4. Endpoints y Controladores

### ProductsController

Gestiona productos, inventario, órdenes de trabajo y subcategorías.

- **GET /api/Products/GetAllProduct**  
  Obtiene la lista completa de productos.

- **GET /api/Products/GetProduct/{id}**  
  Obtiene un producto por su identificador.

- **POST /api/Products/CreateProduct**  
  Crea un nuevo producto.

- **PUT /api/Products/UpdateProduct/{id}**  
  Actualiza los datos de un producto existente.

- **DELETE /api/Products/DeleteProduct/{id}**  
  Elimina un producto por su identificador.

#### Inventario

- **GET /api/Products/GetAllProductInventory**  
  Lista todo el inventario de productos.

- **GET /api/Products/GetProductInventory/{productId}/{locationId}**  
  Obtiene el inventario de un producto en una ubicación específica.

- **POST /api/Products/CreateProductInventory**  
  Crea un registro de inventario de producto.

- **PUT /api/Products/UpdateProductInventory/{productId}/{locationId}**  
  Actualiza el inventario de un producto en una ubicación.

- **DELETE /api/Products/DeleteProductInventory/{productId}/{locationId}**  
  Elimina el inventario de un producto en una ubicación.

#### Consultas Especiales

- **GET /api/Products/GetLowInventory/{threshold}**  
  Ejecuta un procedimiento almacenado para obtener productos con inventario bajo (usa LowInventoryDto).

- **GET /api/Products/GetAllProductListView**  
  Obtiene la vista completa de productos.

- **GET /api/Products/GetProductListView/{productId}**  
  Obtiene la vista de un producto específico.

#### Órdenes de trabajo y subcategorías

- CRUD completo para WorkOrder y ProductSubcategory.

---

### OrdersController

Gestiona órdenes de venta, detalles, clientes y vendedores.

- **GET /api/Orders/GetAllSalesOrderHeader**  
  Lista todos los encabezados de órdenes de venta.

- **GET /api/Orders/GetSalesOrderHeader/{id}**  
  Obtiene un encabezado de orden de venta por su identificador.

- **POST /api/Orders/CreateSalesOrderHeader**  
  Crea un nuevo encabezado de orden de venta.

- **PUT /api/Orders/UpdateSalesOrderHeader/{id}**  
  Actualiza un encabezado de orden de venta.

- **DELETE /api/Orders/DeleteSalesOrderHeader/{id}**  
  Elimina un encabezado de orden de venta.

#### Detalles de orden

- CRUD completo para SalesOrderDetail.

#### Clientes

- CRUD completo para Customer.

#### Vendedores

- CRUD completo para SalesPerson.

#### Consultas Especiales

- **GET /api/Orders/top-products**  
  Ejecuta un procedimiento almacenado para obtener los productos más vendidos (usa TopProductDto).

- **GET /api/Orders/GetAllOrderHeaderView**  
  Obtiene la vista completa de encabezados de órdenes.

- **GET /api/Orders/GetOrderHeaderView/{purchaseOrderId}**  
  Obtiene la vista de encabezados de órdenes por ID de orden de compra.

- **GET /api/Orders/GetAllOrderDetailView**  
  Obtiene la vista completa de detalles de órdenes.

- **GET /api/Orders/GetOrderDetailView/{purchaseOrderId}**  
  Obtiene la vista de detalles de órdenes por ID de orden de compra.

---

### EmployeesController

Gestiona empleados, departamentos y su historial.

- **GET /api/Employees/GetAllEmployee**  
  Lista todos los empleados.

- **GET /api/Employees/GetEmployee/{id}**  
  Obtiene un empleado por su identificador.

- **POST /api/Employees/CreateEmployee**  
  Crea un nuevo empleado.

- **PUT /api/Employees/UpdateEmployee/{id}**  
  Actualiza los datos de un empleado.

- **DELETE /api/Employees/DeleteEmployee/{id}**  
  Elimina un empleado.

#### Departamentos

- CRUD completo para Department.

#### Historial de departamentos

- CRUD completo para EmployeeDepartmentHistory.

#### Consultas Especiales

- **GET /api/Employees/old-employees**  
  Ejecuta un procedimiento almacenado para obtener empleados antiguos (usa OldEmployeeDto).

- **GET /api/Employees/GetAllEmployeeView**  
  Obtiene la vista completa de empleados.

- **GET /api/Employees/GetEmployeeView/{businessEntityId}**  
  Obtiene la vista de empleados por ID de entidad.

- **GET /api/Employees/GetAllEmployeeDepartmentView**  
  Obtiene la vista completa de departamentos de empleados.

- **GET /api/Employees/GetEmployeeDepartmentView/{businessEntityId}**  
  Obtiene la vista de departamentos de empleados por ID de entidad.

- **GET /api/Employees/GetAllEmployeeDepartmentHistoryView**  
  Obtiene la vista completa de historial de departamentos de empleados.

- **GET /api/Employees/GetEmployeeDepartmentHistoryView/{businessEntityId}**  
  Obtiene la vista de historial de departamentos de empleados por ID de entidad.

---

## 5. Modelos y DTOs

### Ejemplo: LowInventoryDto

```json
{
  "ProductId": 0,
  "Name": "string",
  "QuantityPerUnit": "string",
  "UnitPrice": 0,
  "UnitsInStock": 0,
  "UnitsOnOrder": 0,
  "ReorderLevel": 0,
  "Discontinued": true
}
```

### Ejemplo: Customer

```json
{
  "CustomerId": 0,
  "PersonId": 0,
  "StoreId": 0,
  "AccountNumber": "string",
  "rowguid": "string",
  "ModifiedDate": "2023-10-05T14:48:00",
  "NameStyle": true,
  "Title": "string",
  "FirstName": "string",
  "MiddleName": "string",
  "LastName": "string",
  "Suffix": "string",
  "EmailAddress": "string",
  "EmailPromotion": 0,
  "Phone": "string",
  "PasswordHash": "string",
  "PasswordSalt": "string",
  "AdditionalContactInfo": "string",
  "Demographics": "string",
  "rowguid": "string",
  "ModifiedDate": "2023-10-05T14:48:00"
}
```

# Response

```json
{
  "CustomerId": 0,
  "PersonId": 0,
  "StoreId": 0,
  "AccountNumber": "string",
  "rowguid": "string",
  "ModifiedDate": "2023-10-05T14:48:00",
  "NameStyle": true,
  "Title": "string",
  "FirstName": "string",
  "MiddleName": "string",
  "LastName": "string",
  "Suffix": "string",
  "EmailAddress": "string",
  "EmailPromotion": 0,
  "Phone": "string",
  "PasswordHash": "string",
  "PasswordSalt": "string",
  "AdditionalContactInfo": "string",
  "Demographics": "string",
  "rowguid": "string",
  "ModifiedDate": "2023-10-05T14:48:00"
}

```

---

## 6. Lógica de Negocio

- **Validación de datos**: Uso de DataAnnotations y comprobaciones en controladores para asegurar la integridad de los datos.
- **Persistencia**: Entity Framework Core gestiona las operaciones CRUD y las consultas a la base de datos.
- **Consultas especializadas**: Uso de procedimientos almacenados y vistas para reportes y datos agregados.
- **Manejo de errores**: Respuestas estándar HTTP (404 NotFound, 400 BadRequest, 500 InternalServerError).
- **Seguridad**: Middleware para validación de API Key en cada solicitud.
- **Documentación**: Swagger para exploración y pruebas de la API, con ejemplos y descripciones en español.

---

## 7. Seguridad

- **ApiKeyMiddleware**: Middleware que valida la cabecera `X-API-Key` en cada solicitud. Si la clave no es válida, la solicitud no se procesa.
- **HTTPS**: Todas las rutas están protegidas por HTTPS.
- **Autorización**: Uso de `app.UseAuthorization()` para futuras extensiones de seguridad.

---

## 8. Configuración y Extensibilidad

- **Program.cs**: Configura servicios, contexto de datos, Swagger y el pipeline de middleware.
- **Conexión a SQL Server**: La cadena de conexión se obtiene de la configuración.
- **Swagger**: Documenta todos los endpoints y modelos.

---

## 9. Buenas Prácticas

- Métodos asíncronos para escalabilidad.
- Separación de responsabilidades por controlador.
- Uso de DTOs para respuestas especializadas.
- Validación y manejo de errores consistente.
- Documentación en español para facilitar el mantenimiento y la colaboración.

---

## 10. Resumen

AdventureWorks.Enterprise.Api es una API moderna, segura y bien estructurada, que expone todos los recursos empresariales clave de AdventureWorks. Permite operaciones CRUD, consultas especializadas, reportes y acceso a vistas, siguiendo buenas prácticas de arquitectura y desarrollo en .NET 8.

---