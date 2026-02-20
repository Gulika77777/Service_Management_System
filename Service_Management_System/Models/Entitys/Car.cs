using System.ComponentModel.DataAnnotations;

namespace Service_Management_System.Models.Entitys
{
    public class Car
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string PlateNumber { get; set; } = string.Empty;
        [Required]
        public string Model { get; set; } = string.Empty;
        [Required]
        public int ClientId { get; set; }
        public Client Client { get; set; }
        public List<ServiceOrder> ServiceOrders { get; set; }   

    }
}
