using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiProductManagement.Models
{
    [Table("Products", Schema = "dbo")]
    public class Product
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        [StringLength(255)]
        public string Description { get; set; }
        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public double Price { get; set; }
        public DateTime CreatedAt { get; set; }

    }
}
