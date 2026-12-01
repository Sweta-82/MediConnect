using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediConnect.Models
{
    public class EmergencyResource
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int HospitalId { get; set; }

        [ForeignKey(nameof(HospitalId))]
        public Hospital? Hospital { get; set; }

        // Ambulance Tracking
        [Required]
        [Range(0, 500, ErrorMessage = "Total ambulances cannot be negative.")]
        [Display(Name = "Total Ambulances")]
        public int TotalAmbulances { get; set; } = 0;

        [Required]
        [Range(0, 500, ErrorMessage = "Available ambulances cannot be negative.")]
        [Display(Name = "Available Ambulances")]
        public int AvailableAmbulances { get; set; } = 0;

        // Oxygen Cylinder Tracking
        [Required]
        [Range(0, 5000, ErrorMessage = "Total oxygen cylinders cannot be negative.")]
        [Display(Name = "Total Oxygen Cylinders")]
        public int OxygenCylindersTotal { get; set; } = 0;

        [Required]
        [Range(0, 5000, ErrorMessage = "Available oxygen cylinders cannot be negative.")]
        [Display(Name = "Available Oxygen Cylinders")]
        public int OxygenCylindersAvailable { get; set; } = 0;

        // Contact & Emergency Status
        [StringLength(30)]
        [Display(Name = "24/7 Emergency Hotline")]
        public string EmergencyHotline { get; set; } = string.Empty;

        [Display(Name = "24/7 Emergency Service Active")]
        public bool Has24HourEmergency { get; set; } = true;

        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;

        [NotMapped]
        public int OccupiedAmbulances => Math.Max(0, TotalAmbulances - AvailableAmbulances);

        [NotMapped]
        public int OxygenCylindersInUse => Math.Max(0, OxygenCylindersTotal - OxygenCylindersAvailable);

        [NotMapped]
        public bool IsAmbulanceAvailable => AvailableAmbulances > 0;

        [NotMapped]
        public bool IsOxygenAvailable => OxygenCylindersAvailable > 0;
    }
}
