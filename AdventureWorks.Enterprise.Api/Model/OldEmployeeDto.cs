namespace AdventureWorks.Enterprise.Api.Model
{
    /// <summary>
    /// DTO que representa la información básica de un empleado antiguo.
    /// </summary>
    public class OldEmployeeDto
    {
        /// <summary>
        /// Identificador único de la entidad de negocio del empleado.
        /// </summary>
        public int BusinessEntityId { get; set; }

        /// <summary>
        /// Número de identificación nacional del empleado.
        /// </summary>
        public string? NationalIdNumber { get; set; }

        /// <summary>
        /// Identificador de inicio de sesión del empleado.
        /// </summary>
        public string? LoginId { get; set; }

        /// <summary>
        /// Título del puesto de trabajo del empleado.
        /// </summary>
        public string? JobTitle { get; set; }

        /// <summary>
        /// Fecha de contratación del empleado.
        /// </summary>
        public DateTime? HireDate { get; set; }
    }
}
