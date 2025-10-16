using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdventureWorks.Enterprise.Api.Data
{
    /// <summary>
    /// Representa un vendedor en la base de datos de AdventureWorks.
    /// </summary>
    [Table("SalesPerson", Schema = "Sales")]
    public class SalesPerson
    {
        /// <summary>
        /// Identificador único de la entidad de negocio del vendedor.
        /// </summary>
        [Key]
        public int BusinessEntityId { get; set; }

        /// <summary>
        /// Identificador del territorio asignado al vendedor.
        /// </summary>
        public int? TerritoryId { get; set; }

        /// <summary>
        /// Cuota de ventas asignada al vendedor.
        /// </summary>
        public decimal? SalesQuota { get; set; }

        /// <summary>
        /// Bono recibido por el vendedor.
        /// </summary>
        public decimal? Bonus { get; set; }

        /// <summary>
        /// Porcentaje de comisión del vendedor.
        /// </summary>
        public decimal? CommissionPct { get; set; }

        /// <summary>
        /// Ventas realizadas por el vendedor en el año actual.
        /// </summary>
        public decimal? SalesYtd { get; set; }

        /// <summary>
        /// Ventas realizadas por el vendedor en el año anterior.
        /// </summary>
        public decimal? SalesLastYear { get; set; }

        /// <summary>
        /// Identificador único de fila para la sincronización.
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