
using System.ComponentModel.DataAnnotations;

namespace MediConnect.Models
{
    public class Hospital
    {
        public int Id { get; set; }

        [Required]
        public string HospitalName { get; set; } = string.Empty;

        [Required]
        public string Address { get; set; } = string.Empty;

        [Required]
        public string City { get; set; } = string.Empty;

        public string ContactNumber { get; set; } = string.Empty;

        // Overall Bed Information
        public int TotalBeds { get; set; }

        public int AvailableBeds { get; set; }

        // General Ward Beds
        public int GeneralTotalBeds { get; set; }

        public int GeneralAvailableBeds { get; set; }

        // ICU Beds
        public int ICUTotalBeds { get; set; }

        public int ICUAvailableBeds { get; set; }

        // Emergency Beds
        public int EmergencyTotalBeds { get; set; }

        public int EmergencyAvailableBeds { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public ICollection<BloodStock> BloodStocks { get; set; } = new List<BloodStock>();

        public EmergencyResource? EmergencyResource { get; set; }

        [System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public int OccupiedBeds => Math.Max(0, TotalBeds - AvailableBeds);
    }
}
