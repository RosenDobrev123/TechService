using System.ComponentModel.DataAnnotations;

namespace TechService.Models
{
    public class Customer
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = null!;

        [Required]
        [MaxLength(20)]
        public string Phone { get; set; } = null!;

        [MaxLength(100)]
        public string? Email { get; set; }

        public ICollection<Device> Devices { get; set; } = new HashSet<Device>();
    }
}
