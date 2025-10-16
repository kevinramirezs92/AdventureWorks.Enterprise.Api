using System;

namespace AdventureWorks.Enterprise.WebApp.Models
{
    /// <summary>
    /// Representa un producto destacado con información sobre ventas totales.
    /// </summary>
    public class TopProductDto
    {
        /// <summary>
        /// Identificador único del producto.
        /// </summary>
        public int? ProductId { get; set; }

        /// <summary>
        /// Nombre del producto.
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// Cantidad total vendida del producto.
        /// </summary>
        public int? TotalSold { get; set; }
    }
}