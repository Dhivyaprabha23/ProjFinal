using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InvestmentPortfolioApp.Models
{
    public enum RiskLevel
    {
        Low,
        Medium,
        High
    }
    [Table("Risk")]
    public class Risk
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RiskId { get; set; }

        [Required(ErrorMessage = "Portfolio Id is required")]
        [ForeignKey("Portfolio")]
        public int PortfolioId { get; set; }
        public Portfolio Portfolio { get; set; }

        public RiskLevel RiskLevel { get; set; }

        public DateTime AnalysisDate { get; set; } = DateTime.Today;
    }
}
