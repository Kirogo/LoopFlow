using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LoopFlow.Models
{
    [Table("SweepHistories")]
    public class SweepHistory
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int MerchantId { get; set; } // Changed from BuyerId

        [ForeignKey("MerchantId")]
        public virtual Merchant Merchant { get; set; }

        [Column(TypeName = "decimal")]
        public decimal SweepAmount { get; set; }

        [Column(TypeName = "decimal")]
        public decimal SweepPercentage { get; set; }

        [Column(TypeName = "decimal")]
        public decimal BalanceBefore { get; set; }

        [Column(TypeName = "decimal")]
        public decimal BalanceAfter { get; set; }

        [Column(TypeName = "decimal")]
        public decimal LoanBalanceBefore { get; set; }

        [Column(TypeName = "decimal")]
        public decimal LoanBalanceAfter { get; set; }

        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Pending";

        [StringLength(100)]
        public string TransactionReference { get; set; }

        public DateTime SweepDate { get; set; } = DateTime.UtcNow;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}