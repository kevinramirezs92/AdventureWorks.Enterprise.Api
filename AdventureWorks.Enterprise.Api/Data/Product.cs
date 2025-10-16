using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdventureWorks.Enterprise.Api.Data
{
    /// <summary>
    /// Representa un producto en la base de datos de AdventureWorks.
    /// </summary>
    [Table("Product", Schema = "Production")]
    public class Product
    {
        /// <summary>
        /// Identificador único del producto.
        /// </summary>
        [Key]
        public int ProductId { get; set; }

        /// <summary>
        /// Nombre del producto.
        /// </summary>
        [Required]
        [StringLength(50)]
        public string Name { get; set; } = null!;

        /// <summary>
        /// Número de producto.
        /// </summary>
        [Required]
        [StringLength(25)]
        public string ProductNumber { get; set; } = null!;

        /// <summary>
        /// Indica si el producto se fabrica internamente.
        /// </summary>
        [Required]
        public bool MakeFlag { get; set; }

        /// <summary>
        /// Indica si el producto es un bien terminado.
        /// </summary>
        [Required]
        public bool FinishedGoodsFlag { get; set; }

        /// <summary>
        /// Color del producto.
        /// </summary>
        [StringLength(15)]
        public string? Color { get; set; }

        /// <summary>
        /// Nivel de stock de seguridad.
        /// </summary>
        [Required]
        public short SafetyStockLevel { get; set; }

        /// <summary>
        /// Punto de reorden del producto.
        /// </summary>
        [Required]
        public short ReorderPoint { get; set; }

        /// <summary>
        /// Costo estándar del producto.
        /// </summary>
        [Required]
        public decimal StandardCost { get; set; }

        /// <summary>
        /// Precio de lista del producto.
        /// </summary>
        [Required]
        public decimal ListPrice { get; set; }

        /// <summary>
        /// Tamaño del producto.
        /// </summary>
        [StringLength(5)]
        public string? Size { get; set; }

        /// <summary>
        /// Código de unidad de medida para el tamaño.
        /// </summary>
        [StringLength(3)]
        public string? SizeUnitMeasureCode { get; set; }

        /// <summary>
        /// Código de unidad de medida para el peso.
        /// </summary>
        [StringLength(3)]
        public string? WeightUnitMeasureCode { get; set; }

        /// <summary>
        /// Peso del producto.
        /// </summary>
        public decimal? Weight { get; set; }

        /// <summary>
        /// Días requeridos para fabricar el producto.
        /// </summary>
        [Required]
        public int DaysToManufacture { get; set; }

        /// <summary>
        /// Línea de producto.
        /// </summary>
        [StringLength(2)]
        public string? ProductLine { get; set; }

        /// <summary>
        /// Clase del producto.
        /// </summary>
        [StringLength(2)]
        public string? Class { get; set; }

        /// <summary>
        /// Estilo del producto.
        /// </summary>
        [StringLength(2)]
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
        [Required]
        public DateTime SellStartDate { get; set; }

        /// <summary>
        /// Fecha de fin de venta del producto.
        /// </summary>
        public DateTime? SellEndDate { get; set; }

        /// <summary>
        /// Fecha de discontinuación del producto.
        /// </summary>
        public DateTime? DiscontinuedDate { get; set; }

        /// <summary>
        /// Identificador único global del producto.
        /// </summary>
        [Required]
        public Guid Rowguid { get; set; }

        /// <summary>
        /// Fecha de última modificación del producto.
        /// </summary>
        [Required]
        public DateTime ModifiedDate { get; set; }
    }
}