
using System.ComponentModel.DataAnnotations;

namespace MediConnect.Models
{
    public class Doctor
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Specialization { get; set; } = string.Empty;

        public string Hospital { get; set; } = string.Empty;

        public decimal ConsultationFee { get; set; }

        public string Availability { get; set; } = "Available";
    }
}

