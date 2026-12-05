using GymManagement.Models.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Models
{
    [Table("Subscriptions")]
    public class Subscription : IValidatableObject
    {
        [Key]
        public int SubscriptionID { get; set; }

        [Required]
        public int MemberID { get; set; }

        [Required]
        public int PlanID { get; set; }

        [Required, DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required, DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        [Required]
        [EnumDataType(typeof(SubscriptionStatus))]
        public SubscriptionStatus Status { get; set; } = SubscriptionStatus.Active;

        [ForeignKey(nameof(MemberID))]
        public Member Member { get; set; } = null!;

        [ForeignKey(nameof(PlanID))]
        public Plan Plan { get; set; } = null!;

        public ICollection<Payment> Payments { get; set; } = new List<Payment>();

        // Cross-field rule
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (EndDate <= StartDate)
            {
                yield return new ValidationResult(
                    "EndDate must be after StartDate.",
                    new[] { nameof(EndDate) });
            }
        }
    }
}


