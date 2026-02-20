using System.ComponentModel.DataAnnotations;

namespace Service_Management_System.Models.Entitys
{
    public class Client
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        [Required]
        [Phone]
        public string Phone { get; set; } = string.Empty;

        public List<Car> Cars { get; set; } 
       
    }
}
