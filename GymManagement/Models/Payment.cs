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
    [Table("Payments")]
    public class Payment
    {
        [Key]
        public int PaymentID { get; set; }

        [Required]
        public int SubscriptionID { get; set; }

        [Range(typeof(decimal), "0.01", "999999999999.99",
            ErrorMessage = "Amount must be greater than 0.")]
        [Column(TypeName = "decimal(12,2)")]
        public decimal Amount { get; set; }

        [Required, DataType(DataType.Date)]
        public DateTime PaymentDate { get; set; }

        [Required]
        [EnumDataType(typeof(PaymentMethod))]
        public PaymentMethod PaymentMethod { get; set; }

        [Required]
        public int UserID { get; set; }

        [ForeignKey(nameof(SubscriptionID))]
        public Subscription Subscription { get; set; } = null!;

        [ForeignKey(nameof(UserID))]
        public User User { get; set; } = null!;
    }

}




