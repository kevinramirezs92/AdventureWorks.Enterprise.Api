using System;

namespace AdventureWorks.Enterprise.WebApp.Models
{
    /// <summary>
    /// Representa un cliente en el sistema AdventureWorks.
    /// </summary>
    public class Customer
    {
        /// <summary>
        /// Identificador único del cliente.
        /// </summary>
        public int CustomerId { get; set; }

        /// <summary>
        /// Identificador de la persona asociada al cliente, si aplica.
        /// </summary>
        public int? PersonId { get; set; }

        /// <summary>
        /// Identificador de la tienda asociada al cliente, si aplica.
        /// </summary>
        public int? StoreId { get; set; }

        /// <summary>
        /// Identificador del territorio asociado al cliente, si aplica.
        /// </summary>
        public int? TerritoryId { get; set; }

        /// <summary>
        /// Número de cuenta del cliente.
        /// </summary>
        public string AccountNumber { get; set; } = string.Empty;

        /// <summary>
        /// Identificador único global para el cliente.
        /// </summary>
        public Guid Rowguid { get; set; }

        /// <summary>
        /// Fecha de la última modificación del registro del cliente.
        /// </summary>
        public DateTime ModifiedDate { get; set; }
    }
}