using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdventureWorks.Enterprise.Api.Data
{
    /// <summary>
    /// Representa un cliente en el sistema de ventas de AdventureWorks.
    /// </summary>
    [Table("Customer", Schema = "Sales")]
    public class Customer
    {
        /// <summary>
        /// Identificador único del cliente.
        /// </summary>
        [Key]
        public int CustomerId { get; set; }

        /// <summary>
        /// Identificador de la persona asociada al cliente (puede ser nulo).
        /// </summary>
        public int? PersonId { get; set; }

        /// <summary>
        /// Identificador de la tienda asociada al cliente (puede ser nulo).
        /// </summary>
        public int? StoreId { get; set; }

        /// <summary>
        /// Identificador del territorio de ventas asociado al cliente (puede ser nulo).
        /// </summary>
        public int? TerritoryId { get; set; }

        /// <summary>
        /// Número de cuenta del cliente.
        /// </summary>
        [Required]
        [StringLength(10)]
        public string AccountNumber { get; set; } = null!;

        /// <summary>
        /// Identificador único de fila para el cliente (GUID).
        /// </summary>
        [Required]
        public Guid Rowguid { get; set; }

        /// <summary>
        /// Fecha de la última modificación del registro del cliente.
        /// </summary>
        [Required]
        public DateTime ModifiedDate { get; set; }
    }
}