using System;

namespace AdventureWorks.Enterprise.WebApp.Models
{
    /// <summary>
    /// DTO que representa el detalle de una orden de compra.
    /// </summary>
    public class VOrderDetailDto
    {
        /// <summary>
        /// Identificador de la orden de compra.
        /// </summary>
        public int? PurchaseOrderID { get; set; }

        /// <summary>
        /// Identificador del detalle de la orden de compra.
        /// </summary>
        public int? PurchaseOrderDetailID { get; set; }

        /// <summary>
        /// Fecha de vencimiento del pedido.
        /// </summary>
        public DateTime? DueDate { get; set; }

        /// <summary>
        /// Cantidad ordenada.
        /// </summary>
        public short? OrderQty { get; set; }

        /// <summary>
        /// Identificador del producto.
        /// </summary>
        public int? ProductID { get; set; }

        /// <summary>
        /// Nombre del producto.
        /// </summary>
        public string? ProductName { get; set; } = string.Empty;

        /// <summary>
        /// Número de producto.
        /// </summary>
        public string? ProductNumber { get; set; } = string.Empty;

        /// <summary>
        /// Precio unitario del producto.
        /// </summary>
        public decimal? UnitPrice { get; set; }

        /// <summary>
        /// Total de la línea del pedido.
        /// </summary>
        public decimal? LineTotal { get; set; }

        /// <summary>
        /// Cantidad recibida.
        /// </summary>
        public decimal? ReceivedQty { get; set; }

        /// <summary>
        /// Cantidad rechazada.
        /// </summary>
        public decimal? RejectedQty { get; set; }

        /// <summary>
        /// Cantidad almacenada.
        /// </summary>
        public decimal? StockedQty { get; set; }

        /// <summary>
        /// Fecha de última modificación.
        /// </summary>
        public DateTime? ModifiedDate { get; set; }
    }
}