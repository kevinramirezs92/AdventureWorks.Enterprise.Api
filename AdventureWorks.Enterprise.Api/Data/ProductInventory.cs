using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdventureWorks.Enterprise.Api.Data
{
    /// <summary>
    /// Representa el inventario de un producto en una ubicación específica.
    /// </summary>
    [Table("ProductInventory", Schema = "Production")]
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
        [Required]
        [StringLength(10)]
        public string Shelf { get; set; } = null!;

        /// <summary>
        /// Número de contenedor (bin) donde se almacena el producto.
        /// </summary>
        [Required]
        public byte Bin { get; set; }

        /// <summary>
        /// Cantidad de productos disponibles en el inventario.
        /// </summary>
        [Required]
        public short Quantity { get; set; }

        /// <summary>
        /// Identificador único de la fila para la sincronización.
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