using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InvestmentPortfolioApp.Models
{
    public enum ReportType
    {
        Portfolio,
        Risk,
        Asset
    }
    [Table("Report")]
    public class Report
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Required(ErrorMessage = "Report Id is required")]
        public int ReportId { get; set; }

        [Required(ErrorMessage = "Report Type is required"), MaxLength(15)]
        public ReportType ReportType { get; set; }

        [Required]
        public DateTime GeneratedDate { get; set; } = DateTime.Today;

        [ForeignKey("Portfolio")]
        public int PortfolioId { get; set; }
        public Portfolio Portfolio { get; set; }
    }
}
