namespace AdventureWorks.Enterprise.Api.Model
{
    /// <summary>
    /// Representa la información de un empleado y su departamento.
    /// </summary>
    public class VEmployeeDepartment
    {
        /// <summary>
        /// Identificador de la entidad de negocio del empleado.
        /// </summary>
        public int? BusinessEntityId { get; set; }

        /// <summary>
        /// Nombre de pila del empleado.
        /// </summary>
        public string? FirstName { get; set; }

        /// <summary>
        /// Apellido del empleado.
        /// </summary>
        public string? LastName { get; set; }

        /// <summary>
        /// Nombre del departamento al que pertenece el empleado.
        /// </summary>
        public string? Department { get; set; }

        /// <summary>
        /// Nombre del grupo al que pertenece el departamento.
        /// </summary>
        public string? GroupName { get; set; }

        /// <summary>
        /// Fecha de inicio del empleado en el departamento.
        /// </summary>
        public string? StartDate { get; set; }
    }
}