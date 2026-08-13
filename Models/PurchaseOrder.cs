using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LoopFlow.Models
{
    // TABLE 6: PurchaseOrders
    [Table("PurchaseOrders")]
    public class PurchaseOrder
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string OrderNumber { get; set; }

        public int MerchantId { get; set; } // Changed from BuyerId

        [ForeignKey("MerchantId")]
        public virtual Merchant Merchant { get; set; } // Changed from Buyer

        [Column(TypeName = "decimal")]
        public decimal TotalAmount { get; set; }

        [Required]
        [StringLength(50)]
        public string PaymentMethod { get; set; } = "LOOP_BNPL";

        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "PendingApproval";

        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public virtual ICollection<SupplierSplit> SupplierSplits { get; set; } = new List<SupplierSplit>();
        public virtual FinancingRequest FinancingRequest { get; set; }
    }
}