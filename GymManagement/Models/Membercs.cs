using GymManagement.Models.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymManagement.Models
{
    [Table("Members")]
    public class Member
    {
        [Key]
        public int MemberID { get; set; }

        [Required, StringLength(120, MinimumLength = 2)]
        public string FullName { get; set; } = null!;

        [Required, StringLength(30)]
        [RegularExpression(@"^01[0125][0-9]{8}$",
            ErrorMessage = "Phone must be a valid Egyptian mobile number (e.g. 01012345678).")]
        public string Phone { get; set; } = null!;

        [Required]
        [EnumDataType(typeof(Gender))]
        public Gender Gender { get; set; }

        [StringLength(150)]
        [EmailAddress]
        public string? Email { get; set; }

        [Required, DataType(DataType.Date)]
        public DateTime BirthDate { get; set; }

        [StringLength(250)]
        public string? Address { get; set; }

        [Required, DataType(DataType.Date)]
        public DateTime JoinDate { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
    }
}
