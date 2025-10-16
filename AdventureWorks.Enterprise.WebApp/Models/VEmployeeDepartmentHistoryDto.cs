namespace AdventureWorks.Enterprise.WebApp.Models
{
    /// <summary>
    /// DTO que representa el historial de departamento de un empleado.
    /// </summary>
    public class VEmployeeDepartmentHistoryDto
    {
        /// <summary>
        /// Identificador de la entidad de negocio del empleado.
        /// </summary>
        public int BusinessEntityId { get; set; }

        /// <summary>
        /// Título del empleado.
        /// </summary>
        public string? Title { get; set; }

        /// <summary>
        /// Nombre del empleado.
        /// </summary>
        public string? FirstName { get; set; }

        /// <summary>
        /// Segundo nombre del empleado.
        /// </summary>
        public string? MiddleName { get; set; }

        /// <summary>
        /// Apellido del empleado.
        /// </summary>
        public string? LastName { get; set; }

        /// <summary>
        /// Sufijo del nombre del empleado.
        /// </summary>
        public string? Suffix { get; set; }

        /// <summary>
        /// Turno de trabajo del empleado.
        /// </summary>
        public string? Shift { get; set; }

        /// <summary>
        /// Departamento en el que trabaja el empleado.
        /// </summary>
        public string? Department { get; set; }

        /// <summary>
        /// Nombre del grupo al que pertenece el departamento.
        /// </summary>
        public string? GroupName { get; set; }

        /// <summary>
        /// Fecha de inicio en el departamento.
        /// </summary>
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// Fecha de fin en el departamento.
        /// </summary>
        public DateTime? EndDate { get; set; }
    }
}