namespace MediConnect.Models
{
    public class AdminDashboardViewModel
    {
        public int TotalHospitals { get; set; }
        public int TotalUsers { get; set; }

        // Beds Breakdown
        public int TotalBeds { get; set; }
        public int TotalAvailableBeds { get; set; }
        public int TotalOccupiedBeds { get; set; }
        public int TotalGeneralAvailableBeds { get; set; }
        public int TotalICUAvailableBeds { get; set; }
        public int TotalEmergencyAvailableBeds { get; set; }

        // Blood Bank Stats
        public int TotalBloodUnits { get; set; }
        public int LowStockBloodCount { get; set; }
        public int OutOfStockBloodCount { get; set; }
        public Dictionary<string, int> BloodStockByGroup { get; set; } = new();

        // Emergency Resources
        public int TotalAmbulances { get; set; }
        public int AvailableAmbulances { get; set; }
        public int TotalOxygenCylinders { get; set; }
        public int AvailableOxygenCylinders { get; set; }

        // Associated Entities
        public List<Hospital> Hospitals { get; set; } = new();
        public List<Appointment> RecentAppointments { get; set; } = new();
    }
}
