using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediConnect.Models
{
    public class BloodStock
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int HospitalId { get; set; }

        [ForeignKey(nameof(HospitalId))]
        public Hospital? Hospital { get; set; }

        [Required]
        [StringLength(5)]
        [RegularExpression("^(A\\+|A\\-|B\\+|B\\-|AB\\+|AB\\-|O\\+|O\\-)$", ErrorMessage = "Invalid blood group. Must be A+, A-, B+, B-, AB+, AB-, O+, or O-.")]
        public string BloodGroup { get; set; } = string.Empty;

        [Required]
        [Range(0, 100000, ErrorMessage = "Available units cannot be negative.")]
        public int AvailableUnits { get; set; } = 0;

        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;

        [NotMapped]
        public bool IsLowStock => AvailableUnits > 0 && AvailableUnits <= 5;

        [NotMapped]
        public bool IsOutOfStock => AvailableUnits == 0;

        public static readonly string[] ValidBloodGroups = new[]
        {
            "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-"
        };
    }
}
