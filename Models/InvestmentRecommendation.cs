using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LoopFlow.Models
{
    [Table("InvestmentRecommendations")]
    public class InvestmentRecommendation
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int MerchantId { get; set; } // Changed from BuyerId

        [ForeignKey("MerchantId")]
        public virtual Merchant Merchant { get; set; }

        [Required]
        [StringLength(50)]
        public string InvestmentType { get; set; } // Changed from ProductType (MMF, FixedDeposit, TreasuryBill, Bond)

        [StringLength(100)]
        public string ProductName { get; set; }

        [Column(TypeName = "decimal")]
        public decimal RecommendedAmount { get; set; } // Changed from Amount

        [Column(TypeName = "decimal")]
        public decimal InterestRate { get; set; } // Changed from Rate

        public int TermDays { get; set; } // Changed from Tenor

        [StringLength(20)]
        public string Liquidity { get; set; } // High, Medium, Low

        [Required]
        [StringLength(20)]
        public string RiskLevel { get; set; } // Low, Medium, High

        [StringLength(50)]
        public string Status { get; set; } = "Pending";

        public DateTime? RecommendationDate { get; set; } = DateTime.UtcNow;
        public DateTime? ExpiryDate { get; set; }

        public string Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}