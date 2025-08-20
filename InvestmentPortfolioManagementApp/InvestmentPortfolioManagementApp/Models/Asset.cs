using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InvestmentPortfolioApp.Models
{
    public enum AssetType
    {
        Stock,
        Bond,
        MutualFund

    }
    [Table("Asset")]
    public class Asset
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AssetId { get; set; }

        [Required(ErrorMessage = "Portfolio Id is required")]
        [ForeignKey("Portfolio")]
        public int PortfolioId { get; set; }

        public Portfolio Portfolio { get; set; }


        [Required(ErrorMessage = "Asset Type is required")]
        public AssetType AssetType { get; set; }

        [Required(ErrorMessage = "Asset Name is required"), MaxLength(30)]
        public string AssetName { get; set; }

        [Required(ErrorMessage = "Quantity is required")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Purchase price is required")]
        public decimal PurchasePrice { get; set; }

        internal ICollection<Performance> Performances { get; set; }
    }
}
