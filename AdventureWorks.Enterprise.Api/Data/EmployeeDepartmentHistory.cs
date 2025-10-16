using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdventureWorks.Enterprise.Api.Data
{
    /// <summary>
    /// Representa el historial de departamentos de un empleado en la empresa.
    /// </summary>
    [Table("EmployeeDepartmentHistory", Schema = "HumanResources")]
    public class EmployeeDepartmentHistory
    {
        /// <summary>
        /// Identificador único de la entidad de negocio (empleado).
        /// </summary>
        public int BusinessEntityId { get; set; }

        /// <summary>
        /// Identificador del departamento al que pertenece el empleado.
        /// </summary>
        public short DepartmentId { get; set; }

        /// <summary>
        /// Identificador del turno asignado al empleado.
        /// </summary>
        public byte ShiftId { get; set; }

        /// <summary>
        /// Fecha de inicio en el departamento y turno especificados.
        /// </summary>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// Fecha de finalización en el departamento y turno especificados. Puede ser nulo si aún está activo.
        /// </summary>
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// Identificador único de la fila para propósitos de replicación.
        /// </summary>
        [Required]
        public Guid Rowguid { get; set; }

        /// <summary>
        /// Fecha de la última modificación del registro.
        /// </summary>
        [Required]
        public DateTime ModifiedDate { get; set; }
    }
}