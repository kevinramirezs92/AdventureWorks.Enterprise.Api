using System;

namespace AdventureWorks.Enterprise.WebApp.Models
{
    /// <summary>
    /// Representa un departamento dentro de la organización.
    /// </summary>
    public class Department
    {
        /// <summary>
        /// Identificador único del departamento.
        /// </summary>
        public short DepartmentId { get; set; }

        /// <summary>
        /// Nombre del departamento.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Nombre del grupo al que pertenece el departamento.
        /// </summary>
        public string GroupName { get; set; } = string.Empty;

        /// <summary>
        /// Fecha de la última modificación del departamento.
        /// </summary>
        public DateTime ModifiedDate { get; set; }
    }
}