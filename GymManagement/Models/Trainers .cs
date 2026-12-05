using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymManagement.Models
{
    [Table("Trainers")]
    public class Trainer
    {
        [Key]
        public int TrainerID { get; set; }

        [Required, StringLength(120, MinimumLength = 2)]
        public string FullName { get; set; } = null!;

        [Required, StringLength(30)]
        [RegularExpression(@"^01[0125][0-9]{8}$",
            ErrorMessage = "Phone must be a valid Egyptian mobile number.")]
        public string Phone { get; set; } = null!;

        [StringLength(150)]
        [EmailAddress]
        public string? Email { get; set; }

        [Required, StringLength(100)]
        public string Specialty { get; set; } = null!;

        [Range(typeof(decimal), "0", "999999999999.99",
            ErrorMessage = "HourlyRate cannot be negative.")]
        [Column(TypeName = "decimal(12,2)")]
        public decimal HourlyRate { get; set; }

        public bool IsAvailable { get; set; } = true;

        public bool IsActive { get; set; } = true;
    }
}
