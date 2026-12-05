using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Models
{
    [Table("Users")]
    public class User
    {
        [Key]
        public int UserID { get; set; }

        [Required, StringLength(50, MinimumLength = 3)]
        [RegularExpression(@"^[a-zA-Z0-9_.]+$",
            ErrorMessage = "Username can contain letters, digits, '_' and '.' only.")]
        public string Username { get; set; } = null!;

        // Maps to the [Password] column. Store a HASH, never plain text.
        [Required, StringLength(255)]
        [Column("Password")]
        public string PasswordHash { get; set; } = null!;

        [Required, StringLength(120, MinimumLength = 2)]
        public string FullName { get; set; } = null!;

        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }

}
