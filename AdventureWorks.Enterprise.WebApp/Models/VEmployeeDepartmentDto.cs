namespace AdventureWorks.Enterprise.WebApp.Models
{
    /// <summary>
    /// Representa un DTO para la información de empleados y sus departamentos.
    /// </summary>
    public class VEmployeeDepartmentDto
    {
        /// <summary>
        /// Identificador de la entidad de negocio del empleado.
        /// </summary>
        public int? BusinessEntityId { get; set; }

        /// <summary>
        /// Nombre del empleado.
        /// </summary>
        public string? FirstName { get; set; } = string.Empty;

        /// <summary>
        /// Apellido del empleado.
        /// </summary>
        public string? LastName { get; set; } = string.Empty;

        /// <summary>
        /// Nombre del departamento al que pertenece el empleado.
        /// </summary>
        public string? Department { get; set; } = string.Empty;

        /// <summary>
        /// Nombre del grupo al que pertenece el departamento.
        /// </summary>
        public string? GroupName { get; set; } = string.Empty;

        /// <summary>
        /// Fecha de inicio del empleado en el departamento.
        /// </summary>
        public string? StartDate { get; set; } = string.Empty;
    }
}