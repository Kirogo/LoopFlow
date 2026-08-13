using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using LoopFlow.Models;
using LoopFlow.Services;

namespace LoopFlow.Controllers
{
    public class MerchantController : Controller
    {
        private readonly ApplicationDbContext _db = new ApplicationDbContext();
        private readonly LoopApiService _loopApi = new LoopApiService();

        // TEMPORARY: Skip authentication for testing - REMOVE THIS IN PRODUCTION
        private bool SkipAuthForTesting = true;

        public async Task<ActionResult> Index()
        {
            // TEMPORARY: Use a default merchant for testing
            if (SkipAuthForTesting)
            {
                var defaultMerchant = await _db.Merchants
                    .Include(b => b.User)
                    .Include(b => b.CreditLimit)
                    .Include(b => b.SweepConfiguration)
                    .Include(b => b.PurchaseOrders.Select(p => p.SupplierSplits))
                    .Include(b => b.LoanTransactions)
                    .FirstOrDefaultAsync();

                if (defaultMerchant != null)
                {
                    var wallet = await _db.LoopAccounts.FirstOrDefaultAsync(w => w.UserId == defaultMerchant.UserId);
                    ViewBag.Wallet = wallet;
                    return View(defaultMerchant);
                }
                else
                {
                    // No merchants in database - create a test one or show a message
                    ViewBag.ErrorMessage = "No merchants found in the database. Please ensure the database is seeded.";
                    return View("Error");
                }
            }

            var userId = User.Identity.GetUserId();

            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            // Convert userId to int (assuming your User.Id is int)
            if (!int.TryParse(userId, out int userIdInt))
            {
                // If User.Id is string, use this instead
                var merchant = await _db.Merchants
                    .Include(b => b.User)
                    .Include(b => b.CreditLimit)
                    .Include(b => b.SweepConfiguration)
                    .Include(b => b.PurchaseOrders.Select(p => p.SupplierSplits))
                    .Include(b => b.LoanTransactions)
                    .FirstOrDefaultAsync(b => b.UserId.ToString() == userId);

                if (merchant == null) return HttpNotFound();

                var wallet = await _db.LoopAccounts.FirstOrDefaultAsync(w => w.UserId == merchant.UserId);
                ViewBag.Wallet = wallet;

                return View(merchant);
            }

            var merchantInt = await _db.Merchants
                .Include(b => b.User)
                .Include(b => b.CreditLimit)
                .Include(b => b.SweepConfiguration)
                .Include(b => b.PurchaseOrders.Select(p => p.SupplierSplits))
                .Include(b => b.LoanTransactions)
                .FirstOrDefaultAsync(b => b.UserId == userIdInt);

            if (merchantInt == null) return HttpNotFound();

            var walletInt = await _db.LoopAccounts.FirstOrDefaultAsync(w => w.UserId == merchantInt.UserId);
            ViewBag.Wallet = walletInt;

            return View(merchantInt);
        }

        [HttpGet]
        public async Task<ActionResult> CreateRequest()
        {
            // TEMPORARY: Use a default merchant for testing
            if (SkipAuthForTesting)
            {
                var defaultMerchant = await _db.Merchants
                    .Include(b => b.CreditLimit)
                    .FirstOrDefaultAsync();

                var suppliers = await _db.Suppliers
                    .Include(s => s.User)
                    .ToListAsync();

                if (defaultMerchant == null)
                {
                    ViewBag.ErrorMessage = "No merchants found. Please seed the database first.";
                    return View("Error");
                }

                ViewBag.Merchant = defaultMerchant;
                ViewBag.Suppliers = suppliers;
                return View();
            }

            var userId = User.Identity.GetUserId();

            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            if (!int.TryParse(userId, out int userIdInt))
            {
                var merchant = await _db.Merchants
                    .Include(b => b.CreditLimit)
                    .FirstOrDefaultAsync(b => b.UserId.ToString() == userId);

                var suppliers = await _db.Suppliers
                    .Include(s => s.User)
                    .ToListAsync();

                ViewBag.Merchant = merchant;
                ViewBag.Suppliers = suppliers;
                return View();
            }

            var merchantInt = await _db.Merchants
                .Include(b => b.CreditLimit)
                .FirstOrDefaultAsync(b => b.UserId == userIdInt);

            var suppliersInt = await _db.Suppliers
                .Include(s => s.User)
                .ToListAsync();

            ViewBag.Merchant = merchantInt;
            ViewBag.Suppliers = suppliersInt;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateRequest(int supplier1Id, decimal amount1, string desc1, int supplier2Id, decimal amount2, string desc2)
        {
            // TEMPORARY: Use a default merchant for testing
            if (SkipAuthForTesting)
            {
                var defaultMerchant = await _db.Merchants
                    .Include(b => b.CreditLimit)
                    .FirstOrDefaultAsync();

                if (defaultMerchant == null) return HttpNotFound();

                // Check credit limit
                var totalAmount = amount1 + amount2;
                if (defaultMerchant.CreditLimit != null && totalAmount > defaultMerchant.CreditLimit.AvailableCredit)
                {
                    TempData["ErrorMessage"] = "Insufficient credit limit. Please reduce the order amount.";
                    return RedirectToAction("CreateRequest");
                }

                var supplier1 = await _db.Suppliers
                    .Include(s => s.User)
                    .FirstOrDefaultAsync(s => s.Id == supplier1Id);

                var supplier2 = await _db.Suppliers
                    .Include(s => s.User)
                    .FirstOrDefaultAsync(s => s.Id == supplier2Id);

                var poNumber = "ORD-2026-" + new Random().Next(1000, 9999);

                var po = new PurchaseOrder
                {
                    OrderNumber = poNumber,
                    MerchantId = defaultMerchant.Id,
                    TotalAmount = totalAmount,
                    PaymentMethod = "LOOP_BNPL",
                    Status = "PendingSupplierApproval",
                    OrderDate = DateTime.Now
                };
                _db.PurchaseOrders.Add(po);
                await _db.SaveChangesAsync();

                if (supplier1 != null)
                {
                    _db.SupplierSplits.Add(new SupplierSplit
                    {
                        OrderId = po.Id,
                        SupplierId = supplier1.Id,
                        SupplierName = supplier1.User != null ? supplier1.User.BusinessName : supplier1.SupplierCode,
                        SupplierCode = supplier1.SupplierCode,
                        Amount = amount1,
                        ItemDescription = desc1,
                        Quantity = 1,
                        UnitPrice = amount1
                    });
                }

                if (supplier2 != null)
                {
                    _db.SupplierSplits.Add(new SupplierSplit
                    {
                        OrderId = po.Id,
                        SupplierId = supplier2.Id,
                        SupplierName = supplier2.User != null ? supplier2.User.BusinessName : supplier2.SupplierCode,
                        SupplierCode = supplier2.SupplierCode,
                        Amount = amount2,
                        ItemDescription = desc2,
                        Quantity = 1,
                        UnitPrice = amount2
                    });
                }

                var finReq = new FinancingRequest
                {
                    OrderId = po.Id,
                    MerchantId = defaultMerchant.Id,
                    TotalAmount = totalAmount,
                    CreditLimitAtRequest = defaultMerchant.CreditLimit != null ? defaultMerchant.CreditLimit.TotalCreditLimit : 500000.00m,
                    Status = "Pending",
                    Notes = "Merchant requested multi-supplier inventory financing.",
                    RequestDate = DateTime.Now,
                    CreatedAt = DateTime.Now
                };
                _db.FinancingRequests.Add(finReq);
                await _db.SaveChangesAsync();

                TempData["SuccessMessage"] = "Financing Request " + poNumber + " submitted! Sent to Suppliers for approval.";
                return RedirectToAction("Index");
            }

            var userId = User.Identity.GetUserId();

            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            if (!int.TryParse(userId, out int userIdInt))
            {
                var merchant = await _db.Merchants
                    .Include(b => b.CreditLimit)
                    .FirstOrDefaultAsync(b => b.UserId.ToString() == userId);

                if (merchant == null) return HttpNotFound();

                // Check credit limit
                var totalAmount = amount1 + amount2;
                if (merchant.CreditLimit != null && totalAmount > merchant.CreditLimit.AvailableCredit)
                {
                    TempData["ErrorMessage"] = "Insufficient credit limit. Please reduce the order amount.";
                    return RedirectToAction("CreateRequest");
                }

                var supplier1 = await _db.Suppliers
                    .Include(s => s.User)
                    .FirstOrDefaultAsync(s => s.Id == supplier1Id);

                var supplier2 = await _db.Suppliers
                    .Include(s => s.User)
                    .FirstOrDefaultAsync(s => s.Id == supplier2Id);

                var poNumber = "ORD-2026-" + new Random().Next(1000, 9999);

                var po = new PurchaseOrder
                {
                    OrderNumber = poNumber,
                    MerchantId = merchant.Id,
                    TotalAmount = totalAmount,
                    PaymentMethod = "LOOP_BNPL",
                    Status = "PendingSupplierApproval",
                    OrderDate = DateTime.Now
                };
                _db.PurchaseOrders.Add(po);
                await _db.SaveChangesAsync();

                if (supplier1 != null)
                {
                    _db.SupplierSplits.Add(new SupplierSplit
                    {
                        OrderId = po.Id,
                        SupplierId = supplier1.Id,
                        SupplierName = supplier1.User != null ? supplier1.User.BusinessName : supplier1.SupplierCode,
                        SupplierCode = supplier1.SupplierCode,
                        Amount = amount1,
                        ItemDescription = desc1,
                        Quantity = 1,
                        UnitPrice = amount1
                    });
                }

                if (supplier2 != null)
                {
                    _db.SupplierSplits.Add(new SupplierSplit
                    {
                        OrderId = po.Id,
                        SupplierId = supplier2.Id,
                        SupplierName = supplier2.User != null ? supplier2.User.BusinessName : supplier2.SupplierCode,
                        SupplierCode = supplier2.SupplierCode,
                        Amount = amount2,
                        ItemDescription = desc2,
                        Quantity = 1,
                        UnitPrice = amount2
                    });
                }

                var finReq = new FinancingRequest
                {
                    OrderId = po.Id,
                    MerchantId = merchant.Id,
                    TotalAmount = totalAmount,
                    CreditLimitAtRequest = merchant.CreditLimit != null ? merchant.CreditLimit.TotalCreditLimit : 500000.00m,
                    Status = "Pending",
                    Notes = "Merchant requested multi-supplier inventory financing.",
                    RequestDate = DateTime.Now,
                    CreatedAt = DateTime.Now
                };
                _db.FinancingRequests.Add(finReq);
                await _db.SaveChangesAsync();

                TempData["SuccessMessage"] = "Financing Request " + poNumber + " submitted! Sent to Suppliers for approval.";
                return RedirectToAction("Index");
            }

            // Int userId path
            var merchantInt = await _db.Merchants
                .Include(b => b.CreditLimit)
                .FirstOrDefaultAsync(b => b.UserId == userIdInt);

            if (merchantInt == null) return HttpNotFound();

            // Check credit limit
            var totalAmountInt = amount1 + amount2;
            if (merchantInt.CreditLimit != null && totalAmountInt > merchantInt.CreditLimit.AvailableCredit)
            {
                TempData["ErrorMessage"] = "Insufficient credit limit. Please reduce the order amount.";
                return RedirectToAction("CreateRequest");
            }

            var supplier1Int = await _db.Suppliers
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.Id == supplier1Id);

            var supplier2Int = await _db.Suppliers
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.Id == supplier2Id);

            var poNumberInt = "ORD-2026-" + new Random().Next(1000, 9999);

            var poInt = new PurchaseOrder
            {
                OrderNumber = poNumberInt,
                MerchantId = merchantInt.Id,
                TotalAmount = totalAmountInt,
                PaymentMethod = "LOOP_BNPL",
                Status = "PendingSupplierApproval",
                OrderDate = DateTime.Now
            };
            _db.PurchaseOrders.Add(poInt);
            await _db.SaveChangesAsync();

            if (supplier1Int != null)
            {
                _db.SupplierSplits.Add(new SupplierSplit
                {
                    OrderId = poInt.Id,
                    SupplierId = supplier1Int.Id,
                    SupplierName = supplier1Int.User != null ? supplier1Int.User.BusinessName : supplier1Int.SupplierCode,
                    SupplierCode = supplier1Int.SupplierCode,
                    Amount = amount1,
                    ItemDescription = desc1,
                    Quantity = 1,
                    UnitPrice = amount1
                });
            }

            if (supplier2Int != null)
            {
                _db.SupplierSplits.Add(new SupplierSplit
                {
                    OrderId = poInt.Id,
                    SupplierId = supplier2Int.Id,
                    SupplierName = supplier2Int.User != null ? supplier2Int.User.BusinessName : supplier2Int.SupplierCode,
                    SupplierCode = supplier2Int.SupplierCode,
                    Amount = amount2,
                    ItemDescription = desc2,
                    Quantity = 1,
                    UnitPrice = amount2
                });
            }

            var finReqInt = new FinancingRequest
            {
                OrderId = poInt.Id,
                MerchantId = merchantInt.Id,
                TotalAmount = totalAmountInt,
                CreditLimitAtRequest = merchantInt.CreditLimit != null ? merchantInt.CreditLimit.TotalCreditLimit : 500000.00m,
                Status = "Pending",
                Notes = "Merchant requested multi-supplier inventory financing.",
                RequestDate = DateTime.Now,
                CreatedAt = DateTime.Now
            };
            _db.FinancingRequests.Add(finReqInt);
            await _db.SaveChangesAsync();

            TempData["SuccessMessage"] = "Financing Request " + poNumberInt + " submitted! Sent to Suppliers for approval.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<ActionResult> SimulateDailySale(decimal saleAmount)
        {
            // TEMPORARY: Use a default merchant for testing
            if (SkipAuthForTesting)
            {
                var defaultMerchant = await _db.Merchants.FirstOrDefaultAsync();
                if (defaultMerchant == null) return HttpNotFound();

                var sweepEngine = new SweepEngine(_db, _loopApi);
                var result = await sweepEngine.ProcessIncomingSalesCollectionAsync(defaultMerchant.Id, saleAmount);

                if (result != null)
                {
                    TempData["SuccessMessage"] = "Daily Sale of KES " + saleAmount.ToString("N2") + " processed! Automated 30% Sweep executed: KES " + result.SweepAmount.ToString("N2") + " sent to repay loan via LOOP Send Money API.";
                }
                else
                {
                    TempData["InfoMessage"] = "Daily Sale of KES " + saleAmount.ToString("N2") + " processed! No active loan balance requires repayment.";
                }

                return RedirectToAction("Index");
            }

            var userId = User.Identity.GetUserId();

            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            if (!int.TryParse(userId, out int userIdInt))
            {
                var merchant = await _db.Merchants.FirstOrDefaultAsync(b => b.UserId.ToString() == userId);
                if (merchant == null) return HttpNotFound();

                var sweepEngine = new SweepEngine(_db, _loopApi);
                var result = await sweepEngine.ProcessIncomingSalesCollectionAsync(merchant.Id, saleAmount);

                if (result != null)
                {
                    TempData["SuccessMessage"] = "Daily Sale of KES " + saleAmount.ToString("N2") + " processed! Automated 30% Sweep executed: KES " + result.SweepAmount.ToString("N2") + " sent to repay loan via LOOP Send Money API.";
                }
                else
                {
                    TempData["InfoMessage"] = "Daily Sale of KES " + saleAmount.ToString("N2") + " processed! No active loan balance requires repayment.";
                }

                return RedirectToAction("Index");
            }

            var merchantInt = await _db.Merchants.FirstOrDefaultAsync(b => b.UserId == userIdInt);
            if (merchantInt == null) return HttpNotFound();

            var sweepEngineInt = new SweepEngine(_db, _loopApi);
            var resultInt = await sweepEngineInt.ProcessIncomingSalesCollectionAsync(merchantInt.Id, saleAmount);

            if (resultInt != null)
            {
                TempData["SuccessMessage"] = "Daily Sale of KES " + saleAmount.ToString("N2") + " processed! Automated 30% Sweep executed: KES " + resultInt.SweepAmount.ToString("N2") + " sent to repay loan via LOOP Send Money API.";
            }
            else
            {
                TempData["InfoMessage"] = "Daily Sale of KES " + saleAmount.ToString("N2") + " processed! No active loan balance requires repayment.";
            }

            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _db.Dispose();
            base.Dispose(disposing);
        }
    }
}