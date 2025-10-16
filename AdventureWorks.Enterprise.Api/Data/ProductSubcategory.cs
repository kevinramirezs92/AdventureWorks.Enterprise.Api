using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdventureWorks.Enterprise.Api.Data
{
    /// <summary>
    /// Representa una subcategoría de producto en la base de datos.
    /// </summary>
    [Table("ProductSubcategory", Schema = "Production")]
    public class ProductSubcategory
    {
        /// <summary>
        /// Identificador único de la subcategoría de producto.
        /// </summary>
        [Key]
        public int ProductSubcategoryId { get; set; }

        /// <summary>
        /// Identificador de la categoría de producto asociada.
        /// </summary>
        [Required]
        public int ProductCategoryId { get; set; }

        /// <summary>
        /// Nombre de la subcategoría de producto.
        /// </summary>
        [Required]
        [StringLength(50)]
        public string Name { get; set; } = null!;

        /// <summary>
        /// Identificador global único (GUID) de la subcategoría de producto.
        /// </summary>
        [Required]
        public Guid Rowguid { get; set; }

        /// <summary>
        /// Fecha de la última modificación de la subcategoría de producto.
        /// </summary>
        [Required]
        public DateTime ModifiedDate { get; set; }
    }
}