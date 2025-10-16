using System;

namespace AdventureWorks.Enterprise.WebApp.Models
{
    /// <summary>
    /// Representa una orden de trabajo en el sistema.
    /// </summary>
    public class WorkOrder
    {
        /// <summary>
        /// Identificador único de la orden de trabajo.
        /// </summary>
        public int WorkOrderId { get; set; }

        /// <summary>
        /// Identificador del producto asociado a la orden.
        /// </summary>
        public int ProductId { get; set; }

        /// <summary>
        /// Cantidad ordenada en la orden de trabajo.
        /// </summary>
        public int OrderQty { get; set; }

        /// <summary>
        /// Cantidad almacenada después de la producción.
        /// </summary>
        public int StockedQty { get; set; }

        /// <summary>
        /// Cantidad desechada durante el proceso de producción.
        /// </summary>
        public int ScrappedQty { get; set; }

        /// <summary>
        /// Fecha de inicio de la orden de trabajo.
        /// </summary>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// Fecha de finalización de la orden de trabajo, si aplica.
        /// </summary>
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// Fecha límite para completar la orden de trabajo, si aplica.
        /// </summary>
        public DateTime? DueDate { get; set; }

        /// <summary>
        /// Identificador de la razón de desecho, si aplica.
        /// </summary>
        public int? ScrapReasonId { get; set; }

        /// <summary>
        /// Fecha de la última modificación de la orden de trabajo.
        /// </summary>
        public DateTime ModifiedDate { get; set; }
    }
}