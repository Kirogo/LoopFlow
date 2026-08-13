using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LoopFlow.Models
{
    [Table("DelinquencyMonitorings")]
    public class DelinquencyMonitoring
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int MerchantId { get; set; } // Changed from BuyerId

        [ForeignKey("MerchantId")]
        public virtual Merchant Merchant { get; set; }

        public int DaysOverdue { get; set; }

        [Column(TypeName = "decimal")]
        public decimal OutstandingAmount { get; set; }

        [Column(TypeName = "decimal")]
        public decimal InterestAccrued { get; set; }

        [Column(TypeName = "decimal")]
        public decimal PenaltyCharges { get; set; }

        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Active"; // Active, Paid, WrittenOff

        [StringLength(20)]
        public string RiskCategory { get; set; } // Low, Medium, High, Critical

        public DateTime? LastPaymentDate { get; set; }
        public DateTime? NextFollowUpDate { get; set; }

        public string Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}