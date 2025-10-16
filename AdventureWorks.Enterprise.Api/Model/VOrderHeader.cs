using System;

namespace AdventureWorks.Enterprise.Api.Model
{
    /// <summary>
    /// Representa el encabezado de una orden de compra, incluyendo información del empleado, proveedor, método de envío y totales.
    /// </summary>
    public class VOrderHeader
    {
        /// <summary>
        /// Identificador de la orden de compra.
        /// </summary>
        public int? PurchaseOrderID { get; set; }

        /// <summary>
        /// Número de revisión de la orden.
        /// </summary>
        public byte? RevisionNumber { get; set; }

        /// <summary>
        /// Estado de la orden.
        /// </summary>
        public byte? Status { get; set; }

        /// <summary>
        /// Identificador del empleado responsable de la orden.
        /// </summary>
        public int? EmployeeID { get; set; }

        /// <summary>
        /// Nombre del empleado.
        /// </summary>
        public string? FirstName { get; set; }

        /// <summary>
        /// Apellido del empleado.
        /// </summary>
        public string? LastName { get; set; }

        /// <summary>
        /// Usuario de inicio de sesión del empleado.
        /// </summary>
        public string? EmployeeLogin { get; set; }

        /// <summary>
        /// Título del puesto del empleado.
        /// </summary>
        public string? EmployeeJobTitle { get; set; }

        /// <summary>
        /// Identificador del proveedor.
        /// </summary>
        public int? VendorID { get; set; }

        /// <summary>
        /// Nombre del proveedor.
        /// </summary>
        public string? VendorName { get; set; }

        /// <summary>
        /// Identificador del método de envío.
        /// </summary>
        public int? ShipMethodID { get; set; }

        /// <summary>
        /// Nombre del método de envío.
        /// </summary>
        public string? ShipMethodName { get; set; }

        /// <summary>
        /// Fecha en que se realizó la orden.
        /// </summary>
        public DateTime? OrderDate { get; set; }

        /// <summary>
        /// Fecha en que se envió la orden.
        /// </summary>
        public DateTime? ShipDate { get; set; }

        /// <summary>
        /// Subtotal de la orden.
        /// </summary>
        public decimal? SubTotal { get; set; }

        /// <summary>
        /// Monto de impuestos aplicado a la orden.
        /// </summary>
        public decimal? TaxAmt { get; set; }

        /// <summary>
        /// Costo de flete de la orden.
        /// </summary>
        public decimal? Freight { get; set; }

        /// <summary>
        /// Total a pagar por la orden.
        /// </summary>
        public decimal? TotalDue { get; set; }

        /// <summary>
        /// Fecha de la última modificación de la orden.
        /// </summary>
        public DateTime? ModifiedDate { get; set; }
    }
}
