using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdventureWorks.Enterprise.Api.Data
{
    /// <summary>
    /// Representa una orden de trabajo en el sistema de producción.
    /// </summary>
    [Table("WorkOrder", Schema = "Production")]
    public class WorkOrder
    {
        /// <summary>
        /// Identificador único de la orden de trabajo.
        /// </summary>
        [Key]
        public int WorkOrderId { get; set; }

        /// <summary>
        /// Identificador del producto asociado a la orden de trabajo.
        /// </summary>
        [Required]
        public int ProductId { get; set; }

        /// <summary>
        /// Cantidad de productos solicitados en la orden.
        /// </summary>
        [Required]
        public int OrderQty { get; set; }

        /// <summary>
        /// Cantidad de productos almacenados.
        /// </summary>
        [Required]
        public int StockedQty { get; set; }

        /// <summary>
        /// Cantidad de productos descartados.
        /// </summary>
        [Required]
        public int ScrappedQty { get; set; }

        /// <summary>
        /// Fecha de inicio de la orden de trabajo.
        /// </summary>
        [Required]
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
        /// Identificador de la razón de descarte, si aplica.
        /// </summary>
        public int? ScrapReasonId { get; set; }

        /// <summary>
        /// Fecha de la última modificación de la orden de trabajo.
        /// </summary>
        [Required]
        public DateTime ModifiedDate { get; set; }
    }
}