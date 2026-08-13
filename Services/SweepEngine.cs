using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using LoopFlow.Models;

namespace LoopFlow.Services
{
    public class SweepEngine
    {
        private readonly ApplicationDbContext _db;
        private readonly ILoopApiService _loopApi;

        public SweepEngine(ApplicationDbContext db, ILoopApiService loopApi)
        {
            _db = db;
            _loopApi = loopApi;
        }

        public async Task<SweepHistory> ProcessIncomingSalesCollectionAsync(int merchantId, decimal saleAmount)
        {
            var merchant = await _db.Merchants // Renamed from Buyers
                .Include(b => b.CreditLimit)
                .Include(b => b.SweepConfiguration)
                .Include(b => b.User)
                .FirstOrDefaultAsync(b => b.Id == merchantId);

            if (merchant == null || merchant.CreditLimit == null || merchant.CreditLimit.UsedCredit <= 0)
                return null;

            var sweepPct = merchant.SweepConfiguration != null ? merchant.SweepConfiguration.FixedPercentage ?? merchant.CreditLimit.SweepPercentage : merchant.CreditLimit.SweepPercentage;
            var sweepAmount = Math.Min(saleAmount * (sweepPct / 100.00m), merchant.CreditLimit.UsedCredit);

            if (sweepAmount <= 0) return null;

            var loanBalBefore = merchant.CreditLimit.UsedCredit;
            merchant.CreditLimit.UsedCredit -= sweepAmount;
            merchant.CreditLimit.AvailableCredit += sweepAmount;
            var loanBalAfter = merchant.CreditLimit.UsedCredit;

            var loopRef = await _loopApi.SendMoneyDisbursementAsync("LOOP-BANK-REPAYMENT", sweepAmount, "SWEEP-" + merchant.MerchantCode);

            // Add Loan Transaction
            var loanTxn = new LoanTransaction
            {
                MerchantId = merchant.Id, // Renamed from BuyerId
                TransactionType = "Sweep",
                Amount = sweepAmount,
                PrincipalAmount = sweepAmount * 0.95m,
                InterestAmount = sweepAmount * 0.05m,
                BalanceBefore = loanBalBefore,
                BalanceAfter = loanBalAfter,
                Status = "Completed",
                TransactionReference = loopRef,
                Notes = "Automated " + sweepPct + "% Daily Repayment Sweep from incoming IPN sale of KES " + saleAmount.ToString("N2")
            };
            _db.LoanTransactions.Add(loanTxn);

            // Add Sweep History
            var sweepHist = new SweepHistory
            {
                MerchantId = merchant.Id, // Renamed from BuyerId
                SweepAmount = sweepAmount,
                SweepPercentage = sweepPct,
                BalanceBefore = saleAmount,
                BalanceAfter = saleAmount - sweepAmount,
                LoanBalanceBefore = loanBalBefore,
                LoanBalanceAfter = loanBalAfter,
                Status = "Completed",
                TransactionReference = loopRef,
                SweepDate = DateTime.UtcNow
            };
            _db.SweepHistories.Add(sweepHist);

            await _db.SaveChangesAsync();
            return sweepHist;
        }
    }
}