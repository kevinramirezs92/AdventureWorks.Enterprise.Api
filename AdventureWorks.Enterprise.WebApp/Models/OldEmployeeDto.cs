using System;

namespace AdventureWorks.Enterprise.WebApp.Models
{
    /// <summary>
    /// DTO que representa la información básica de un empleado antiguo.
    /// </summary>
    public class OldEmployeeDto
    {
        /// <summary>
        /// Identificador único de la entidad de negocio del empleado.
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
        /// Fecha de nacimiento del empleado.
        /// </summary>
        public DateTime? BirthDate { get; set; }

        /// <summary>
        /// Fecha de contratación del empleado.
        /// </summary>
        public DateTime? HireDate { get; set; }

        /// <summary>
        /// Título del puesto de trabajo del empleado.
        /// </summary>
        public string? JobTitle { get; set; } = string.Empty;

        /// <summary>
        /// Edad del empleado.
        /// </summary>
        public int? Age { get; set; }
    }
}