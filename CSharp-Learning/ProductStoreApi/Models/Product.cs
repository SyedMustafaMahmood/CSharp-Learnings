using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductStoreApi.Models
{
    public class Product
    {
        //[Key]

        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Brand { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Range(0,10000)]
        public int Stock { get; set; }

        [StringLength(50)]
        public string Category { get; set; } = string.Empty;
    }
}
