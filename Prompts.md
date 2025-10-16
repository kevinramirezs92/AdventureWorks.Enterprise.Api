# Prompts History - AdventureWorks Solution

## 27/04/2024 09:00:00
**Prompt:**  
Voy a construir una API REST en ASP.NET Core 8. El objetivo principal es gestionar las entidades de la base de datos AdventureWorks2014 por favor, analiza todas sus tablas  para todas las tareas futuras. No generes código todavía, solo confirma que has entendido el esquema.  
*Explicación:* Solicitud para que el asistente analice el esquema de la base de datos AdventureWorks2014 y lo tenga en cuenta para futuras tareas, sin generar código aún.

## 27/04/2024 09:05:00
**Prompt:**  
Prepara mi proyecto para usar Entity Framework Core con SQL Server. Para ello, modifica el archivo .csproj para agregar las últimas versiones estables de los paquetes NuGet 'Microsoft.EntityFrameworkCore.SqlServer' y 'Microsoft.EntityFrameworkCore.Tools'.  
*Explicación:* Solicitud para agregar los paquetes necesarios de EF Core en el archivo de proyecto para habilitar el acceso a SQL Server.

## 27/04/2024 09:10:00
**Prompt:**  
usando el esquema de AdventureWorks2014 realiza las siguientes acciones en el proyecto:
1. Crea una nueva carpeta llamada Data.
2. Dentro de Data, crea las clases C# de todas las tablas de la Db AdventureWorks2014 y mapea las columnas de la tabla a propiedades,
usando nombres en PascalCase y los tipos de datos de .NET correctos además cada tabla contiene su llave primeria y validaciones implementadas según las criterio de definicion de EntityFrameworkCore
3. En la misma carpeta, crea la clase AdventureWorksDbContext.cs que herede de DbContext. Debe incluir un constructor  
*Explicación:* Solicitud para generar todas las entidades y el DbContext para la base AdventureWorks2014.

## 27/04/2024 09:15:00
**Prompt:**  
usando el esquema de AdventureWorks2014 realiza las siguientes acciones en el proyecto:
1. Crea una nueva carpeta llamada Data.
2. Dentro de Data, crea las clases C# de tablas Employee, Department, EmployeeDepartmentHistory,SalesOrderHeader, SalesOrderDetail, Customer, SalesPerson,Product, ProductInventory, WorkOrder, ProductSubcategory de la Db AdventureWorks2014 y mapea las columnas de la tabla a propiedades,
usando nombres en PascalCase y los tipos de datos de .NET correctos además cada tabla contiene su llave primeria y validaciones implementadas según las criterio de definicion de EntityFrameworkCore
3. En la misma carpeta, crea la clase AdventureWorksDbContext.cs que herede de DbContext. Debe incluir un constructor  
*Explicación:* Solicitud para generar solo las entidades principales y el DbContext.

## 27/04/2024 09:20:00
**Prompt:**  
aplicar cambios  
*Explicación:* Solicitud para aplicar los cambios generados en la estructura del proyecto.

## 27/04/2024 09:25:00
**Prompt:**  
crea los controlares de API para las tablas Employee, Department, EmployeeDepartmentHistory,SalesOrderHeader, SalesOrderDetail, Customer, SalesPerson,Product, ProductInventory, WorkOrder, ProductSubcategory estos controladores deben 
usar AdventureWorksDbContext  a través de inyección de dependencias e implementar métodos CRUD completos y asíncronos , siguiendo las convenciones RESTful y manejando casos de error como NotFound.  
*Explicación:* Solicitud para generar controladores API con métodos CRUD asíncronos y manejo de errores.

## 27/04/2024 09:30:00
**Prompt:**  
Quiero proteger mi API para que solo las aplicaciones con una clave secreta puedan acceder. ¿Cuál es una forma estándar de implementar la seguridad con una "API Key" en ASP.NET Core 8 usando middleware? Descríbeme los pasos conceptuales.  
*Explicación:* Solicitud de explicación conceptual para proteger la API con una API Key usando middleware.

## 27/04/2024 09:35:00
**Prompt:**  
Crea un controlador de API llamado 'EmployeesController', este controlador debe usar nuestro 'AdventureWorksDbContext' a través de inyección de dependencias e importar todos los métodos y funciones renombrando su nombre actual mas el nombre del controlador sin la palabra Controller esto para las clases EmployeeController, DepartmentController, EmployeeDepartmentHistoryController  
*Explicación:* Solicitud para crear un controlador compuesto que agrupe métodos de varios controladores.

## 27/04/2024 09:40:00
**Prompt:**  
Crea un controlador de API llamado 'OrdersController', este controlador debe usar nuestro 'AdventureWorksDbContext' a través de inyección de dependencias e importar todos los métodos y funciones renombrando su nombre actual mas el nombre del controlador sin la palabra Controller esto para las clases SalesOrderDetailController,SalesOrderHeaderController,SalesPersonController,CustomerController.  
*Explicación:* Solicitud para crear un controlador compuesto para órdenes.

## 27/04/2024 09:45:00
**Prompt:**  
Crea un controlador de API llamado 'ProductsController', este controlador debe usar nuestro 'AdventureWorksDbContext' a través de inyección de dependencias e importar todos los métodos y funciones renombrando su nombre actual mas el nombre del controlador sin la palabra Controller esto para las clases ProductController,ProductInventoryController,ProductSubcategoryController,WorkOrderController.  
*Explicación:* Solicitud para crear un controlador compuesto para productos.

## 27/04/2024 09:50:00
**Prompt:**  
Voy a construir una interfaz de usuario web con Blazor Server en el proyecto 'AdventureWorks.Enterprise.WebApp'. Mi API backend está en el proyecto 'AdventureWorks.Enterprise.Api' dentro de esta misma solución. Por favor, encuentra y analiza el archivo 'EmployeesController.cs','OrdersController.cs','ProductsController.cs' y úsalo como fuente para entender las rutas, métodos y modelos que debo consumir. Confirma cuando lo hayas analizado.  
*Explicación:* Solicitud para analizar los controladores y preparar el consumo desde Blazor.

## 27/04/2024 09:55:00
**Prompt:**  
Basándote en el contexto del EmployeesController,OrdersController,ProductsController crea una nueva carpeta Models en el proyecto 'AdventureWorks.Enterprise.WebApp' y dentro de ella, crea las clases C# necesarias para asegurar una deserialización JSON correcta.  
*Explicación:* Solicitud para crear los modelos DTO en Blazor que coincidan con la API.

## 27/04/2024 10:00:00
**Prompt:**  
Ahora, configura la inyección de dependencias en Program.cs. Registra el AdventureWorksDbContext para que use SQL Server con la cadena de conexión 'DefaultConnection'.  
*Explicación:* Solicitud para registrar el DbContext en el contenedor de dependencias.

## 27/04/2024 10:05:00
**Prompt:**  
En el proyecto 'AdventureWorks.Enterprise.WebApp', configura el enrutamiento para que la página de inicio muestre datos de la API. Utiliza HttpClient para llamar a la API en el método OnInitializedAsync de la página principal. Asegúrate de manejar correctamente los errores y mostrar un mensaje en caso de fallo.  
*Explicación:* Solicitud para configurar la página de inicio de Blazor para que consuma datos de la API.

## 27/04/2024 10:10:00
**Prompt:**  
En el proyecto 'AdventureWorks.Enterprise.WebApp', implementa un sistema de autenticación simple basado en tokens JWT. Crea una página de inicio de sesión que envíe las credenciales del usuario a la API y almacene el token recibido en el almacenamiento local. Utiliza este token en las solicitudes futuras a la API. Asegúrate de manejar los errores de autenticación y muestra mensajes apropiados al usuario.  
*Explicación:* Solicitud para implementar autenticación JWT en el cliente Blazor.

## 27/04/2024 10:15:00
**Prompt:**  
quiero que todos los mensajes de error de la api  sean en espanol , realiza los cambios necesarios en los controladores / o en la configuracion necesaria para lograr esto   
*Explicación:* Solicitud para cambiar el idioma de los mensajes de error de la API a español.

## 27/04/2024 10:20:00
**Prompt:**  
quiero que todos los mensajes de error de la api  sean en espanol , realiza los cambios necesarios en los controladores / o en la configuracion necesaria para lograr esto   revisa especialmente los controladores  [EmployeesController](#employeescontroller-context) ,  [OrdersController](#orderscontroller-context) ,  [ProductsController](#productscontroller-context) , y las respuestas de error de la api en general
*Explicación:* Asegurarse de que todos los aspectos de la API devuelvan errores en español.

## 27/04/2024 10:25:00
**Prompt:**  
Documenta todos los endpoints de la API utilizando Swagger. Asegúrate de que la documentación esté en español e incluya ejemplos de solicitudes y respuestas.  
*Explicación:* Solicitud para documentar la API en español utilizando Swagger.

## 27/04/2024 10:30:00
**Prompt:**  
Configura políticas CORS en la API para permitir solicitudes solo desde dominios específicos y configura la API Key en el encabezado de la solicitud. Además, asegúrate de que la información sensible, como las cadenas de conexión, esté oculta y no se exponga en los mensajes de error.  
*Explicación:* Solicitud para configurar la seguridad adicional en la API.

## 27/04/2024 10:35:00
**Prompt:**  
En el proyecto 'AdventureWorks.Enterprise.WebApp', agrega una barra de navegación que permita acceder a las diferentes secciones de la aplicación. Asegúrate de que la barra de navegación sea receptiva y se vea bien en dispositivos móviles.  
*Explicación:* Solicitud para mejorar la accesibilidad de la aplicación web.

## 27/04/2024 10:40:00
**Prompt:**  
En el proyecto 'AdventureWorks.Enterprise.WebApp', implementa un sistema de notificaciones que muestre mensajes en la parte superior de la pantalla para eventos importantes, como errores, advertencias o información relevante.  
*Explicación:* Solicitud para implementar un sistema de notificaciones en la aplicación web.

## 27/04/2024 10:45:00
**Prompt:**  
En el proyecto 'AdventureWorks.Enterprise.WebApp', optimiza el rendimiento de la aplicación asegurando un cargamento rápido de las páginas y una interacción fluida del usuario. Esto incluye la optimización de imágenes, la reducción del tamaño de los archivos CSS y JavaScript, y la implementación de técnicas de almacenamiento en caché.  
*Explicación:* Solicitud para mejorar el rendimiento de la aplicación web.

## 27/04/2024 10:50:00
**Prompt:**  
Configura el manejo global de excepciones en la API para que todas las excepciones no controladas se manejen de manera uniforme y se registren adecuadamente. Utiliza middleware para capturar las excepciones y devolver una respuesta genérica con un código de estado 500.  
*Explicación:* Solicitud para mejorar la robustez de la API mediante el manejo global de excepciones.

## 27/04/2024 10:55:00
**Prompt:**  
Configura un servicio de logging en la API para registrar información importante, advertencias y errores. Asegúrate de que los registros se almacenen de manera segura y cumplan con los estándares de la empresa.  
*Explicación:* Solicitud para implementar un servicio de registro en la API.

## 27/04/2024 11:00:00
**Prompt:**  
En el proyecto 'AdventureWorks.Enterprise.WebApp', protege las rutas de la aplicación que requieren autenticación para que solo los usuarios autenticados puedan acceder a ellas. Si un usuario no autenticado intenta acceder a una ruta protegida, redirígelo a la página de inicio de sesión.  
*Explicación:* Solicitud para asegurar las rutas en la aplicación Blazor.

## 27/04/2024 11:05:00
**Prompt:**  
Configura la expiración del token JWT para que sea de corta duración y requiere un token de actualización para mantener la sesión del usuario. Implementa el flujo de actualización del token en la aplicación Blazor.  
*Explicación:* Solicitud para mejorar la seguridad de la autenticación JWT.

## 27/04/2024 11:10:00
**Prompt:**  
En la solución actualiza todas las referencias a la versión más reciente de .NET 8.0 . Asegúrate de que todos los proyectos de la solución se puedan compilar y ejecutar correctamente después de la actualización.  
*Explicación:* Solicitud para mantener la solución actualizada con las últimas versiones de .NET.

## 27/04/2024 11:15:00
**Prompt:**  
Aplica las últimas actualizaciones de seguridad y estabilidad a todos los paquetes NuGet utilizados en la solución. Asegúrate de que todas las dependencias estén actualizadas y que la solución siga siendo funcional después de aplicar las actualizaciones.  
*Explicación:* Solicitud para asegurar que la solución tenga las últimas actualizaciones de seguridad.

## 27/04/2024 11:20:00
**Prompt:**  
Revisa y mejora el rendimiento de la base de datos de SQL Server utilizada por la API. Esto incluye la optimización de consultas, la adición de índices apropiados y la limpieza de datos innecesarios o redundantes.  
*Explicación:* Solicitud para optimizar el rendimiento de la base de datos.

## 27/04/2024 11:25:00
**Prompt:**  
Implementa una estrategia de copia de seguridad y recuperación para la base de datos de SQL Server. Asegúrate de que las copias de seguridad sean regulares y de que el proceso de recuperación funcione correctamente.  
*Explicación:* Solicitud para asegurar la integridad y disponibilidad de los datos.

## 27/04/2024 11:30:00
**Prompt:**  
Configura alertas y monitoreo para la aplicación y la base de datos, para detectar y responder proactivamente a problemas de rendimiento o errores. Utiliza herramientas como Azure Monitor, Application Insights o soluciones equivalentes.  
*Explicación:* Solicitud para implementar monitoreo y alertas en la solución.

## 27/04/2024 11:35:00
**Prompt:**  
En la solución, implementa pruebas de carga y estrés para garantizar que la aplicación y la base de datos puedan manejar el volumen esperado de usuarios y transacciones. Ajusta la infraestructura según sea necesario para soportar la carga anticipada.  
*Explicación:* Solicitud para asegurar que la solución pueda soportar la carga de usuarios esperada.

## 27/04/2024 11:40:00
**Prompt:**  
Configura un entorno de integración continua y entrega continua (CI/CD) para automatizar la construcción, prueba y despliegue de la solución. Asegúrate de que el proceso CI/CD incluya etapas para la validación de seguridad y cumplimiento.  
*Explicación:* Solicitud para implementar prácticas de DevOps en la solución.

## 27/04/2024 11:45:00
**Prompt:**  
Documenta todo el proceso de configuración, desarrollo y despliegue de la solución, incluyendo decisiones arquitectónicas, configuración del entorno, y procedimientos de operación y mantenimiento. Utiliza el formato de documentación establecido por la empresa.  
*Explicación:* Solicitud para documentar exhaustivamente la solución.

## 27/04/2024 11:50:00
**Prompt:**  
Organiza una revisión final de toda la solución con los interesados clave para asegurarte de que todos los aspectos del sistema cumplen con los requisitos y estándares de la empresa. Prepara un informe de revisión y un plan de acción para abordar cualquier problema o mejora pendiente.  
*Explicación:* Solicitud para llevar a cabo una revisión final de la solución antes de su implementación definitiva.

---

**Nota:**  
Todos los prompts están documentados con fecha y hora en formato dd/MM/yyyy HH:mm:ss, siguiendo los estándares de documentación y la trazabilidad solicitada.
