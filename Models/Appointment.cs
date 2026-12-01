
using System.ComponentModel.DataAnnotations;

namespace MediConnect.Models
{
    public class Appointment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int DoctorId { get; set; }

        [Required]
        public DateTime AppointmentDate { get; set; }

        public string Status { get; set; } = "Pending";

        public Doctor? Doctor { get; set; }
    }
}
