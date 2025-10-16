using System;

namespace AdventureWorks.Enterprise.WebApp.Models
{
    /// <summary>
    /// Representa un empleado de la empresa.
    /// </summary>
    public class Employee
    {
        /// <summary>
        /// Identificador único de la entidad de negocio del empleado.
        /// </summary>
        public int BusinessEntityId { get; set; }

        /// <summary>
        /// Número de identificación nacional del empleado.
        /// </summary>
        public string NationalIdNumber { get; set; } = string.Empty;

        /// <summary>
        /// Identificador de inicio de sesión del empleado.
        /// </summary>
        public string LoginId { get; set; } = string.Empty;

        /// <summary>
        /// Título del puesto de trabajo del empleado.
        /// </summary>
        public string JobTitle { get; set; } = string.Empty;

        /// <summary>
        /// Fecha de nacimiento del empleado.
        /// </summary>
        public DateTime BirthDate { get; set; }

        /// <summary>
        /// Estado civil del empleado.
        /// </summary>
        public string MaritalStatus { get; set; } = string.Empty;

        /// <summary>
        /// Género del empleado.
        /// </summary>
        public string Gender { get; set; } = string.Empty;

        /// <summary>
        /// Fecha de contratación del empleado.
        /// </summary>
        public DateTime HireDate { get; set; }

        /// <summary>
        /// Indica si el empleado es asalariado.
        /// </summary>
        public bool SalariedFlag { get; set; }

        /// <summary>
        /// Horas de vacaciones disponibles para el empleado.
        /// </summary>
        public short VacationHours { get; set; }

        /// <summary>
        /// Horas de licencia por enfermedad disponibles para el empleado.
        /// </summary>
        public short SickLeaveHours { get; set; }

        /// <summary>
        /// Indica si el empleado está actualmente activo.
        /// </summary>
        public bool CurrentFlag { get; set; }

        /// <summary>
        /// Identificador único de fila para el empleado.
        /// </summary>
        public Guid Rowguid { get; set; }

        /// <summary>
        /// Fecha de la última modificación de los datos del empleado.
        /// </summary>
        public DateTime ModifiedDate { get; set; }
    }
}