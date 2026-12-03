using System.ComponentModel.DataAnnotations;

namespace TechService.Models
{
    public class Customer
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;

        [MaxLength(20)]
        public string? Phone { get; set; }

        public ICollection<Device> Devices { get; set; } = new HashSet<Device>();
    }
}
