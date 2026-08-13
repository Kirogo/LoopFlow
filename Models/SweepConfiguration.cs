using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LoopFlow.Models
{
    [Table("SweepConfigurations")]
    public class SweepConfiguration
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int MerchantId { get; set; } // Changed from BuyerId

        [ForeignKey("MerchantId")]
        public virtual Merchant Merchant { get; set; }

        [Column(TypeName = "decimal")]
        public decimal? FixedPercentage { get; set; } = 30.00m;

        [Column(TypeName = "decimal")]
        public decimal? MinimumBalanceThreshold { get; set; } = 100.00m;

        [Column(TypeName = "decimal")]
        public decimal? MaximumSweepAmount { get; set; } = 1000000.00m;

        public bool IsActive { get; set; } = true;
        public string Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}