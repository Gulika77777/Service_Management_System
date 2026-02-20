using System.ComponentModel.DataAnnotations;

namespace Service_Management_System.Models.Entitys
{
    public class ServiceOrder
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int CarId { get; set; }
        public Car Car { get; set; }
        [Required]
        public string Description { get; set; } = string.Empty;
        [Required]
        public string Status { get; set; } = string.Empty;
        [Range(0,100000)]
        public decimal Price { get; set; }
        public DateTime CreatedAt { get; set; } 
    }
}
