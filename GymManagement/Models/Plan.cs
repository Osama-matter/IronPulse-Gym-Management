using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymManagement.Models
{
    [Table("Plans")]
    public class Plan
    {
        [Key]
        public int PlanID { get; set; }

        [Required, StringLength(100, MinimumLength = 2)]
        public string PlanName { get; set; } = null!;

        [Range(1, 3650, ErrorMessage = "DurationDays must be greater than 0.")]
        public int DurationDays { get; set; }

        [Range(typeof(decimal), "0.01", "999999999999.99",
            ErrorMessage = "Price must be greater than 0.")]
        [Column(TypeName = "decimal(12,2)")]
        public decimal Price { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
    }
}
