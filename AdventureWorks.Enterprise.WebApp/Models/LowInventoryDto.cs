using System;

namespace AdventureWorks.Enterprise.WebApp.Models
{
    /// <summary>
    /// DTO que representa información de productos con bajo inventario.
    /// </summary>
    public class LowInventoryDto
    {
        /// <summary>
        /// Identificador único del producto.
        /// </summary>
        public int? ProductId { get; set; }

        /// <summary>
        /// Nombre del producto.
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// Número de producto.
        /// </summary>
        public string? ProductNumber { get; set; }

        /// <summary>
        /// Línea de producto.
        /// </summary>
        public string? ProductLine { get; set; }

        /// <summary>
        /// Clase del producto.
        /// </summary>
        public string? Class { get; set; }

        /// <summary>
        /// Estilo del producto.
        /// </summary>
        public string? Style { get; set; }

        /// <summary>
        /// Tamaño del producto.
        /// </summary>
        public string? Size { get; set; }

        /// <summary>
        /// Peso del producto.
        /// </summary>
        public decimal? Weight { get; set; }

        /// <summary>
        /// Precio de lista del producto.
        /// </summary>
        public decimal? ListPrice { get; set; }

        /// <summary>
        /// Identificador de la ubicación del inventario.
        /// </summary>
        public short? LocationID { get; set; }

        /// <summary>
        /// Nombre de la ubicación del inventario.
        /// </summary>
        public string? LocationName { get; set; }

        /// <summary>
        /// Cantidad disponible en inventario.
        /// </summary>
        public short? Quantity { get; set; } // Quantity is smallint in ProductInventory

        /// <summary>
        /// Identificador de la subcategoría del producto.
        /// </summary>
        public int? ProductSubcategoryID { get; set; }

        /// <summary>
        /// Nombre de la subcategoría del producto.
        /// </summary>
        public string? SubcategoryName { get; set; }

        /// <summary>
        /// Identificador de la categoría del producto.
        /// </summary>
        public int? ProductCategoryID { get; set; }

        /// <summary>
        /// Nombre de la categoría del producto.
        /// </summary>
        public string? CategoryName { get; set; }

        /// <summary>
        /// Identificador del modelo del producto.
        /// </summary>
        public int? ProductModelID { get; set; }

        /// <summary>
        /// Nombre del modelo del producto.
        /// </summary>
        public string? ModelName { get; set; }
    }
}