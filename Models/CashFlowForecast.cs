using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LoopFlow.Models
{
    [Table("CashFlowForecasts")]
    public class CashFlowForecast
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int MerchantId { get; set; } // Changed from BuyerId

        [ForeignKey("MerchantId")]
        public virtual Merchant Merchant { get; set; }

        public int DaysForecast { get; set; } = 30;

        [Column(TypeName = "decimal")]
        public decimal ProjectedIncome { get; set; } // Changed from ProjectedInflow

        [Column(TypeName = "decimal")]
        public decimal ProjectedExpenses { get; set; } // Changed from ProjectedOutflow

        [Column(TypeName = "decimal")]
        public decimal ProjectedBalance { get; set; }

        [Column(TypeName = "decimal")]
        public decimal CurrentBalance { get; set; }

        [Column(TypeName = "decimal")]
        public decimal DeficitAmount { get; set; }

        [Column(TypeName = "decimal")]
        public decimal SurplusAmount { get; set; }

        public DateTime ForecastDate { get; set; } = DateTime.UtcNow;

        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Active";

        public string Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}