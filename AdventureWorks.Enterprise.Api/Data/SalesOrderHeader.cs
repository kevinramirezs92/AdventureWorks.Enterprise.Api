using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdventureWorks.Enterprise.Api.Data
{
    /// <summary>
    /// Representa el encabezado de una orden de venta en el sistema AdventureWorks.
    /// </summary>
    [Table("SalesOrderHeader", Schema = "Sales")]
    public class SalesOrderHeader
    {
        /// <summary>
        /// Identificador único de la orden de venta.
        /// </summary>
        [Key]
        public int SalesOrderId { get; set; }

        /// <summary>
        /// Número de revisión de la orden.
        /// </summary>
        [Required]
        public byte RevisionNumber { get; set; }

        /// <summary>
        /// Fecha en que se realizó la orden.
        /// </summary>
        [Required]
        public DateTime OrderDate { get; set; }

        /// <summary>
        /// Fecha límite para completar la orden.
        /// </summary>
        [Required]
        public DateTime DueDate { get; set; }

        /// <summary>
        /// Fecha en que se envió la orden.
        /// </summary>
        public DateTime? ShipDate { get; set; }

        /// <summary>
        /// Estado actual de la orden.
        /// </summary>
        [Required]
        public byte Status { get; set; }

        /// <summary>
        /// Indica si la orden fue realizada en línea.
        /// </summary>
        [Required]
        public bool OnlineOrderFlag { get; set; }

        /// <summary>
        /// Número de la orden de venta.
        /// </summary>
        [Required]
        [StringLength(25)]
        public string SalesOrderNumber { get; set; } = null!;

        /// <summary>
        /// Número de la orden de compra asociada.
        /// </summary>
        [StringLength(25)]
        public string? PurchaseOrderNumber { get; set; }

        /// <summary>
        /// Número de cuenta del cliente.
        /// </summary>
        [StringLength(15)]
        public string? AccountNumber { get; set; }

        /// <summary>
        /// Identificador del cliente.
        /// </summary>
        [Required]
        public int CustomerId { get; set; }

        /// <summary>
        /// Identificador del vendedor asociado.
        /// </summary>
        public int? SalesPersonId { get; set; }

        /// <summary>
        /// Identificador del territorio de ventas.
        /// </summary>
        public int? TerritoryId { get; set; }

        /// <summary>
        /// Identificador de la dirección de facturación.
        /// </summary>
        [Required]
        public int BillToAddressId { get; set; }

        /// <summary>
        /// Identificador de la dirección de envío.
        /// </summary>
        [Required]
        public int ShipToAddressId { get; set; }

        /// <summary>
        /// Identificador del método de envío.
        /// </summary>
        [Required]
        public int ShipMethodId { get; set; }

        /// <summary>
        /// Identificador de la tarjeta de crédito utilizada.
        /// </summary>
        public int? CreditCardId { get; set; }

        /// <summary>
        /// Código de aprobación de la tarjeta de crédito.
        /// </summary>
        [StringLength(15)]
        public string? CreditCardApprovalCode { get; set; }

        /// <summary>
        /// Identificador de la tasa de cambio de moneda.
        /// </summary>
        public int? CurrencyRateId { get; set; }

        /// <summary>
        /// Subtotal de la orden.
        /// </summary>
        [Required]
        public decimal SubTotal { get; set; }

        /// <summary>
        /// Monto de impuestos aplicado a la orden.
        /// </summary>
        [Required]
        public decimal TaxAmt { get; set; }

        /// <summary>
        /// Monto de flete aplicado a la orden.
        /// </summary>
        [Required]
        public decimal Freight { get; set; }

        /// <summary>
        /// Total a pagar por la orden.
        /// </summary>
        [Required]
        public decimal TotalDue { get; set; }

        /// <summary>
        /// Comentarios adicionales sobre la orden.
        /// </summary>
        [StringLength(128)]
        public string? Comment { get; set; }

        /// <summary>
        /// Identificador único de la fila para propósitos de replicación.
        /// </summary>
        [Required]
        public Guid Rowguid { get; set; }

        /// <summary>
        /// Fecha de la última modificación de la orden.
        /// </summary>
        [Required]
        public DateTime ModifiedDate { get; set; }
    }
}