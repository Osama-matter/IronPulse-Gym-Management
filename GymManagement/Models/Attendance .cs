using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymManagement.Models
{
    [Table("Attendance")]
    public class Attendance
    {
        [Key]
        public int AttendanceID { get; set; }

        [Required]
        public int MemberID { get; set; }

        [Required]
        [Column(TypeName = "datetime2(0)")]
        public DateTime CheckInTime { get; set; } = DateTime.Now;

        [Column(TypeName = "datetime2(0)")]
        public DateTime? CheckOutTime { get; set; }

        [ForeignKey(nameof(MemberID))]
        public Member Member { get; set; } = null!;
    }
}
