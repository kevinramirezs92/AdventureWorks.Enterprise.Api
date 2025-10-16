using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdventureWorks.Enterprise.Api.Data
{
    /// <summary>
    /// Representa un empleado en la base de datos de AdventureWorks.
    /// </summary>
    [Table("Employee", Schema = "HumanResources")]
    public class Employee
    {
        /// <summary>
        /// Identificador único de la entidad de negocio del empleado.
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int BusinessEntityId { get; set; }

        /// <summary>
        /// Número de identificación nacional del empleado.
        /// </summary>
        [Required]
        [StringLength(15)]
        public string NationalIdNumber { get; set; } = null!;

        /// <summary>
        /// Identificador de inicio de sesión del empleado.
        /// </summary>
        [Required]
        [StringLength(256)]
        public string LoginId { get; set; } = null!;

        /// <summary>
        /// Título del puesto de trabajo del empleado.
        /// </summary>
        [Required]
        [StringLength(50)]
        public string JobTitle { get; set; } = null!;

        /// <summary>
        /// Fecha de nacimiento del empleado.
        /// </summary>
        [Required]
        public DateTime BirthDate { get; set; }

        /// <summary>
        /// Estado civil del empleado (por ejemplo, 'S' para soltero, 'M' para casado).
        /// </summary>
        [Required]
        [StringLength(1)]
        public string MaritalStatus { get; set; } = null!;

        /// <summary>
        /// Género del empleado ('M' para masculino, 'F' para femenino).
        /// </summary>
        [Required]
        [StringLength(1)]
        public string Gender { get; set; } = null!;

        /// <summary>
        /// Fecha de contratación del empleado.
        /// </summary>
        [Required]
        public DateTime HireDate { get; set; }

        /// <summary>
        /// Indica si el empleado es asalariado.
        /// </summary>
        [Required]
        public bool SalariedFlag { get; set; }

        /// <summary>
        /// Horas de vacaciones disponibles para el empleado.
        /// </summary>
        [Required]
        public short VacationHours { get; set; }

        /// <summary>
        /// Horas de licencia por enfermedad disponibles para el empleado.
        /// </summary>
        [Required]
        public short SickLeaveHours { get; set; }

        /// <summary>
        /// Indica si el empleado está actualmente activo.
        /// </summary>
        [Required]
        public bool CurrentFlag { get; set; }

        /// <summary>
        /// Identificador único de fila para el empleado.
        /// </summary>
        [Required]
        public Guid Rowguid { get; set; }

        /// <summary>
        /// Fecha de la última modificación del registro del empleado.
        /// </summary>
        [Required]
        public DateTime ModifiedDate { get; set; }
    }
}