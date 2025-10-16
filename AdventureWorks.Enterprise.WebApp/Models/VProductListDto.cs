using System;

namespace AdventureWorks.Enterprise.WebApp.Models
{
    /// <summary>
    /// DTO que representa la información de un producto en la lista de productos.
    /// </summary>
    public class VProductListDto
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
        /// Indica si el producto es fabricado internamente.
        /// </summary>
        public bool? MakeFlag { get; set; }

        /// <summary>
        /// Indica si el producto es un bien terminado.
        /// </summary>
        public bool? FinishedGoodsFlag { get; set; }

        /// <summary>
        /// Color del producto.
        /// </summary>
        public string? Color { get; set; }

        /// <summary>
        /// Nivel de stock de seguridad.
        /// </summary>
        public short? SafetyStockLevel { get; set; }

        /// <summary>
        /// Punto de reorden del producto.
        /// </summary>
        public short? ReorderPoint { get; set; }

        /// <summary>
        /// Costo estándar del producto.
        /// </summary>
        public decimal? StandardCost { get; set; }

        /// <summary>
        /// Precio de lista del producto.
        /// </summary>
        public decimal? ListPrice { get; set; }

        /// <summary>
        /// Tamaño del producto.
        /// </summary>
        public string? Size { get; set; }

        /// <summary>
        /// Código de unidad de medida para el tamaño.
        /// </summary>
        public string? SizeUnitMeasureCode { get; set; }

        /// <summary>
        /// Código de unidad de medida para el peso.
        /// </summary>
        public string? WeightUnitMeasureCode { get; set; }

        /// <summary>
        /// Peso del producto.
        /// </summary>
        public decimal? Weight { get; set; }

        /// <summary>
        /// Días requeridos para fabricar el producto.
        /// </summary>
        public int? DaysToManufacture { get; set; }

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
        /// Identificador de la subcategoría del producto.
        /// </summary>
        public int? ProductSubcategoryId { get; set; }

        /// <summary>
        /// Identificador del modelo de producto.
        /// </summary>
        public int? ProductModelId { get; set; }

        /// <summary>
        /// Fecha de inicio de venta del producto.
        /// </summary>
        public DateTime? SellStartDate { get; set; }

        /// <summary>
        /// Fecha de finalización de venta del producto.
        /// </summary>
        public DateTime? SellEndDate { get; set; }

        /// <summary>
        /// Fecha de discontinuación del producto.
        /// </summary>
        public DateTime? DiscontinuedDate { get; set; }

        /// <summary>
        /// Identificador único global del producto.
        /// </summary>
        public Guid? Rowguid { get; set; }

        /// <summary>
        /// Fecha de última modificación del producto.
        /// </summary>
        public DateTime? ModifiedDate { get; set; }

        /// <summary>
        /// Cantidad de inventario disponible del producto.
        /// </summary>
        public int? InventoryQuantity { get; set; }
    }
}