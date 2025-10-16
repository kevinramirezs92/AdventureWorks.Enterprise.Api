using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdventureWorks.Enterprise.Api.Data
{
    /// <summary>
    /// Representa el detalle de una orden de venta en el sistema.
    /// </summary>
    [Table("SalesOrderDetail", Schema = "Sales")]
    public class SalesOrderDetail
    {
        /// <summary>
        /// Identificador de la orden de venta.
        /// </summary>
        public int SalesOrderId { get; set; }

        /// <summary>
        /// Identificador único del detalle de la orden de venta.
        /// </summary>
        public int SalesOrderDetailId { get; set; }

        /// <summary>
        /// Número de seguimiento del transportista.
        /// </summary>
        [StringLength(25)]
        public string? CarrierTrackingNumber { get; set; }

        /// <summary>
        /// Cantidad de productos en la orden.
        /// </summary>
        [Required]
        public short OrderQty { get; set; }

        /// <summary>
        /// Identificador del producto.
        /// </summary>
        [Required]
        public int ProductId { get; set; }

        /// <summary>
        /// Identificador de la oferta especial aplicada.
        /// </summary>
        [Required]
        public int SpecialOfferId { get; set; }

        /// <summary>
        /// Precio unitario del producto.
        /// </summary>
        [Required]
        public decimal UnitPrice { get; set; }

        /// <summary>
        /// Descuento aplicado al precio unitario.
        /// </summary>
        [Required]
        public decimal UnitPriceDiscount { get; set; }

        /// <summary>
        /// Total de la línea calculado.
        /// </summary>
        [Required]
        public decimal LineTotal { get; set; }

        /// <summary>
        /// Identificador único de la fila (GUID).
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