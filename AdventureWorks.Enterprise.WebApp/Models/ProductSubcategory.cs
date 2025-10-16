using System;

namespace AdventureWorks.Enterprise.WebApp.Models
{
    /// <summary>
    /// Representa una subcategoría de producto en el sistema.
    /// </summary>
    public class ProductSubcategory
    {
        /// <summary>
        /// Identificador único de la subcategoría de producto.
        /// </summary>
        public int ProductSubcategoryId { get; set; }

        /// <summary>
        /// Identificador de la categoría de producto asociada.
        /// </summary>
        public int ProductCategoryId { get; set; }

        /// <summary>
        /// Nombre de la subcategoría de producto.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Identificador global único (GUID) de la subcategoría.
        /// </summary>
        public Guid Rowguid { get; set; }

        /// <summary>
        /// Fecha de la última modificación de la subcategoría.
        /// </summary>
        public DateTime ModifiedDate { get; set; }
    }
}