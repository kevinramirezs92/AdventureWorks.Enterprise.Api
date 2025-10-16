using System;

namespace AdventureWorks.Enterprise.WebApp.Models
{
    /// <summary>
    /// Representa el historial de departamentos de un empleado.
    /// </summary>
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
        /// Fecha de finalización en el departamento y turno especificados. Puede ser nula si la asignación está activa.
        /// </summary>
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// Identificador único de fila para la sincronización.
        /// </summary>
        public Guid Rowguid { get; set; }

        /// <summary>
        /// Fecha de la última modificación del registro.
        /// </summary>
        public DateTime ModifiedDate { get; set; }
    }
}