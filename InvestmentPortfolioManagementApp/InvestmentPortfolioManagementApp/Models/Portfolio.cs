
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InvestmentPortfolioApp.Models
{
    [Table("Portfolio")]
    public class Portfolio
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PortfolioId { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }
        public User User { get; set; }

        [Required(ErrorMessage = "Portfolio Name is required"), MaxLength(30)]
        public string PortfolioName { get; set; }

        public DateTime CreationDate { get; set; } = DateTime.Now;

        public ICollection<Asset> Assets { get; set; } = new List<Asset>();
        public ICollection<Risk> Risks { get; set; } = new List<Risk>();
    }
}
