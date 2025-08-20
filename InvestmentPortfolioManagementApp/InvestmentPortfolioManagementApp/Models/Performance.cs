using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InvestmentPortfolioApp.Models
{
    [Table("Performance")]
    public class Performance
    {
        [Key, Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PerformanceId { get; set; }

        [Required(ErrorMessage = "Asset Id is required")]
        [ForeignKey("Asset")]
        public int AssetId { get; set; }
        public Asset Asset { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal CurrentValue { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal ProfitLoss { get; set; }

        public DateTime LastUpdatedDate { get; set; }
    }
}
