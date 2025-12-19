using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CrudOperation.Model
{
    public class Product
    {
        [Key] // Primary key
        public int Id { get; set; }

        [Required]
        [MinLength(3)]
        [MaxLength(100)]
        public string Name { get; set; }

        public string Description { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)] 
        public decimal Price { get; set; }

        [Required]
        [Range(0, int.MaxValue)] 
        public int Stock { get; set; }

        public string Category { get; set; }

        [ForeignKey("User")]
        public int CreatedBy { get; set; }
    }
}
