using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdventureWorks.Enterprise.Api.Data
{
    /// <summary>
    /// Representa un departamento dentro de la organización AdventureWorks.
    /// </summary>
    [Table("Department", Schema = "HumanResources")]
    public class Department
    {
        /// <summary>
        /// Identificador único del departamento.
        /// </summary>
        [Key]
        public short DepartmentId { get; set; }

        /// <summary>
        /// Nombre del departamento.
        /// </summary>
        [Required]
        [StringLength(50)]
        public string Name { get; set; } = null!;

        /// <summary>
        /// Nombre del grupo al que pertenece el departamento.
        /// </summary>
        [Required]
        [StringLength(50)]
        public string GroupName { get; set; } = null!;

        /// <summary>
        /// Fecha de la última modificación del registro del departamento.
        /// </summary>
        [Required]
        public DateTime ModifiedDate { get; set; }
    }
}