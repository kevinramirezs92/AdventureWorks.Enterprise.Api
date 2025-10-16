using System;

namespace AdventureWorks.Enterprise.WebApp.Models
{
    /// <summary>
    /// Representa el inventario de un producto en una ubicación específica.
    /// </summary>
    public class ProductInventory
    {
        /// <summary>
        /// Identificador único del producto.
        /// </summary>
        public int ProductId { get; set; }

        /// <summary>
        /// Identificador de la ubicación donde se almacena el producto.
        /// </summary>
        public short LocationId { get; set; }

        /// <summary>
        /// Estante donde se encuentra el producto.
        /// </summary>
        public string Shelf { get; set; } = string.Empty;

        /// <summary>
        /// Número de contenedor (bin) donde se almacena el producto.
        /// </summary>
        public byte Bin { get; set; }

        /// <summary>
        /// Cantidad de productos disponibles en el inventario.
        /// </summary>
        public short Quantity { get; set; }

        /// <summary>
        /// Identificador único de la fila para propósitos de replicación.
        /// </summary>
        public Guid Rowguid { get; set; }

        /// <summary>
        /// Fecha de la última modificación del registro de inventario.
        /// </summary>
        public DateTime ModifiedDate { get; set; }
    }
}