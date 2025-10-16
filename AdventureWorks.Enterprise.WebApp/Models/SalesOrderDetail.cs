using System;

namespace AdventureWorks.Enterprise.WebApp.Models
{
    /// <summary>
    /// Representa el detalle de una orden de venta, incluyendo información del producto, cantidad, precios y seguimiento.
    /// </summary>
    public class SalesOrderDetail
    {
        /// <summary>
        /// Identificador de la orden de venta asociada.
        /// </summary>
        public int SalesOrderId { get; set; }

        /// <summary>
        /// Identificador único del detalle de la orden de venta.
        /// </summary>
        public int SalesOrderDetailId { get; set; }

        /// <summary>
        /// Número de seguimiento del transportista para el envío.
        /// </summary>
        public string? CarrierTrackingNumber { get; set; }

        /// <summary>
        /// Cantidad de productos ordenados.
        /// </summary>
        public short OrderQty { get; set; }

        /// <summary>
        /// Identificador del producto vendido.
        /// </summary>
        public int ProductId { get; set; }

        /// <summary>
        /// Identificador de la oferta especial aplicada.
        /// </summary>
        public int SpecialOfferId { get; set; }

        /// <summary>
        /// Precio unitario del producto.
        /// </summary>
        public decimal UnitPrice { get; set; }

        /// <summary>
        /// Descuento aplicado al precio unitario.
        /// </summary>
        public decimal UnitPriceDiscount { get; set; }

        /// <summary>
        /// Total de la línea calculado (precio unitario menos descuento multiplicado por cantidad).
        /// </summary>
        public decimal LineTotal { get; set; }

        /// <summary>
        /// Identificador único de la fila (GUID).
        /// </summary>
        public Guid Rowguid { get; set; }

        /// <summary>
        /// Fecha de la última modificación del detalle de la orden.
        /// </summary>
        public DateTime ModifiedDate { get; set; }
    }
}