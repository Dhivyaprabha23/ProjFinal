using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InvestmentPortfolioApp.Models
{
    public enum Role
    {
        Investor,
        Admin
    }
    [Table("User")]
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Username is required"), MaxLength(30)]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Password is required"), MaxLength(30)]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required(ErrorMessage = "Email is required"), MaxLength(30)]
        [RegularExpression(@".+@gmail\.com$", ErrorMessage = "Email must end with @gmail.com")]

        public string Email { get; set; }

        [Required(ErrorMessage = "Role is required")]
        public Role Role { get; set; }

        public ICollection<Portfolio>? Portfolios { get; set; }
    }
}
