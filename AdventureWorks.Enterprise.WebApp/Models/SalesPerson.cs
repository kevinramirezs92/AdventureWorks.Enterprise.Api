using System;

namespace AdventureWorks.Enterprise.WebApp.Models
{
    /// <summary>
    /// Representa un vendedor en la empresa, incluyendo información de territorio, cuotas y ventas.
    /// </summary>
    public class SalesPerson
    {
        /// <summary>
        /// Identificador único de la entidad de negocio del vendedor.
        /// </summary>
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
        public Guid Rowguid { get; set; }

        /// <summary>
        /// Fecha de la última modificación de los datos del vendedor.
        /// </summary>
        public DateTime ModifiedDate { get; set; }
    }
}