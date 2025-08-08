using System.ComponentModel.DataAnnotations;

namespace MyWebApiApp.Data
{
    public class Merchandise
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        public string Description { get; set; }
        [Range(0, double.MaxValue, ErrorMessage = "Price must be greater than zero")]
        public double Price { get; set; }
        public byte discount { get; set; }
    }
}
