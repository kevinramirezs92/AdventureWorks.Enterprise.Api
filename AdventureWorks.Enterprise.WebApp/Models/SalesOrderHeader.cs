using System;

namespace AdventureWorks.Enterprise.WebApp.Models
{
    /// <summary>
    /// Representa la cabecera de una orden de venta en el sistema.
    /// </summary>
    public class SalesOrderHeader
    {
        /// <summary>
        /// Identificador único de la orden de venta.
        /// </summary>
        public int SalesOrderId { get; set; }

        /// <summary>
        /// Número de revisión de la orden.
        /// </summary>
        public byte RevisionNumber { get; set; }

        /// <summary>
        /// Fecha en que se realizó la orden.
        /// </summary>
        public DateTime OrderDate { get; set; }

        /// <summary>
        /// Fecha límite para completar la orden.
        /// </summary>
        public DateTime DueDate { get; set; }

        /// <summary>
        /// Fecha en que se envió la orden. Puede ser nula si aún no se ha enviado.
        /// </summary>
        public DateTime? ShipDate { get; set; }

        /// <summary>
        /// Estado actual de la orden.
        /// </summary>
        public byte Status { get; set; }

        /// <summary>
        /// Indica si la orden fue realizada en línea.
        /// </summary>
        public bool OnlineOrderFlag { get; set; }

        /// <summary>
        /// Número de la orden de venta.
        /// </summary>
        public string SalesOrderNumber { get; set; } = string.Empty;

        /// <summary>
        /// Número de la orden de compra del cliente. Puede ser nulo.
        /// </summary>
        public string? PurchaseOrderNumber { get; set; }

        /// <summary>
        /// Número de cuenta del cliente. Puede ser nulo.
        /// </summary>
        public string? AccountNumber { get; set; }

        /// <summary>
        /// Identificador del cliente asociado a la orden.
        /// </summary>
        public int CustomerId { get; set; }

        /// <summary>
        /// Identificador del vendedor asociado. Puede ser nulo.
        /// </summary>
        public int? SalesPersonId { get; set; }

        /// <summary>
        /// Identificador del territorio de ventas. Puede ser nulo.
        /// </summary>
        public int? TerritoryId { get; set; }

        /// <summary>
        /// Identificador de la dirección de facturación.
        /// </summary>
        public int BillToAddressId { get; set; }

        /// <summary>
        /// Identificador de la dirección de envío.
        /// </summary>
        public int ShipToAddressId { get; set; }

        /// <summary>
        /// Identificador del método de envío.
        /// </summary>
        public int ShipMethodId { get; set; }

        /// <summary>
        /// Identificador de la tarjeta de crédito utilizada. Puede ser nulo.
        /// </summary>
        public int? CreditCardId { get; set; }

        /// <summary>
        /// Código de aprobación de la tarjeta de crédito. Puede ser nulo.
        /// </summary>
        public string? CreditCardApprovalCode { get; set; }

        /// <summary>
        /// Identificador de la tasa de cambio de moneda. Puede ser nulo.
        /// </summary>
        public int? CurrencyRateId { get; set; }

        /// <summary>
        /// Subtotal de la orden antes de impuestos y flete.
        /// </summary>
        public decimal SubTotal { get; set; }

        /// <summary>
        /// Monto de impuestos aplicado a la orden.
        /// </summary>
        public decimal TaxAmt { get; set; }

        /// <summary>
        /// Monto de flete aplicado a la orden.
        /// </summary>
        public decimal Freight { get; set; }

        /// <summary>
        /// Total a pagar por la orden.
        /// </summary>
        public decimal TotalDue { get; set; }

        /// <summary>
        /// Comentarios adicionales sobre la orden. Puede ser nulo.
        /// </summary>
        public string? Comment { get; set; }

        /// <summary>
        /// Identificador único de la fila (GUID).
        /// </summary>
        public Guid Rowguid { get; set; }

        /// <summary>
        /// Fecha de la última modificación de la orden.
        /// </summary>
        public DateTime ModifiedDate { get; set; }
    }
}