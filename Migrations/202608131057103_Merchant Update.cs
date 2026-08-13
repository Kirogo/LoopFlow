namespace LoopFlow.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MerchantUpdate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.AuditLogs",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.Int(),
                        ActionType = c.String(nullable: false, maxLength: 50),
                        EntityType = c.String(maxLength: 50),
                        EntityId = c.Int(),
                        OldValue = c.String(),
                        NewValue = c.String(),
                        IpAddress = c.String(maxLength: 50),
                        UserAgent = c.String(maxLength: 255),
                        Timestamp = c.DateTime(nullable: false),
                        Success = c.Boolean(nullable: false),
                        ErrorMessage = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Users", t => t.UserId)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.Users",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Email = c.String(nullable: false, maxLength: 255),
                        PhoneNumber = c.String(nullable: false, maxLength: 20),
                        FullName = c.String(nullable: false, maxLength: 255),
                        BusinessName = c.String(maxLength: 255),
                        Role = c.String(nullable: false, maxLength: 50),
                        PasswordHash = c.String(nullable: false),
                        Salt = c.String(nullable: false, maxLength: 255),
                        IsActive = c.Boolean(nullable: false),
                        IsVerified = c.Boolean(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                        LastLoginAt = c.DateTime(),
                        RefreshToken = c.String(),
                        RefreshTokenExpiry = c.DateTime(),
                        LoopAccount_Id = c.Int(),
                        MerchantProfile_Id = c.Int(),
                        SupplierProfile_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.LoopAccounts", t => t.LoopAccount_Id)
                .ForeignKey("dbo.Merchant", t => t.MerchantProfile_Id)
                .ForeignKey("dbo.Suppliers", t => t.SupplierProfile_Id)
                .Index(t => t.LoopAccount_Id)
                .Index(t => t.MerchantProfile_Id)
                .Index(t => t.SupplierProfile_Id);
            
            CreateTable(
                "dbo.LoopAccounts",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.Int(nullable: false),
                        LoopAccountId = c.String(maxLength: 255),
                        LoopWalletId = c.String(maxLength: 255),
                        WalletNumber = c.String(maxLength: 50),
                        AccountNumber = c.String(maxLength: 50),
                        LoopCustomerCode = c.String(maxLength: 100),
                        IsWalletCreated = c.Boolean(nullable: false),
                        IsAccountLinked = c.Boolean(nullable: false),
                        WalletBalance = c.Decimal(nullable: false, precision: 18, scale: 2),
                        AccountBalance = c.Decimal(nullable: false, precision: 18, scale: 2),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                        LastBalanceCheck = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Users", t => t.UserId)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.Merchant",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.Int(nullable: false),
                        MerchantCode = c.String(nullable: false, maxLength: 50),
                        BusinessCategory = c.String(maxLength: 100),
                        YearsInBusiness = c.Int(),
                        AverageMonthlySpend = c.Decimal(precision: 18, scale: 2),
                        CreditScore = c.Int(),
                        IsCreditApproved = c.Boolean(nullable: false),
                        TotalPurchases = c.Decimal(nullable: false, precision: 18, scale: 2),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                        CreditLimit_Id = c.Int(),
                        SweepConfiguration_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.CreditLimits", t => t.CreditLimit_Id)
                .ForeignKey("dbo.SweepConfigurations", t => t.SweepConfiguration_Id)
                .ForeignKey("dbo.Users", t => t.UserId)
                .Index(t => t.UserId)
                .Index(t => t.CreditLimit_Id)
                .Index(t => t.SweepConfiguration_Id);
            
            CreateTable(
                "dbo.CreditLimits",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MerchantId = c.Int(nullable: false),
                        TotalCreditLimit = c.Decimal(nullable: false, precision: 18, scale: 2),
                        UsedCredit = c.Decimal(nullable: false, precision: 18, scale: 2),
                        AvailableCredit = c.Decimal(nullable: false, precision: 18, scale: 2),
                        InterestRate = c.Decimal(nullable: false, precision: 18, scale: 2),
                        FacilityFeeRate = c.Decimal(nullable: false, precision: 18, scale: 2),
                        InsuranceFeeRate = c.Decimal(nullable: false, precision: 18, scale: 2),
                        SweepPercentage = c.Decimal(nullable: false, precision: 18, scale: 2),
                        MaxExposureLimit = c.Decimal(precision: 18, scale: 2),
                        IsActive = c.Boolean(nullable: false),
                        ApprovedDate = c.DateTime(),
                        ExpiryDate = c.DateTime(),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Merchant", t => t.MerchantId)
                .Index(t => t.MerchantId);
            
            CreateTable(
                "dbo.FinancingRequests",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        OrderId = c.Int(nullable: false),
                        MerchantId = c.Int(nullable: false),
                        TotalAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        CreditLimitAtRequest = c.Decimal(nullable: false, precision: 18, scale: 2),
                        RequestDate = c.DateTime(nullable: false),
                        Status = c.String(nullable: false, maxLength: 50),
                        ApprovedDate = c.DateTime(),
                        RejectedDate = c.DateTime(),
                        RejectionReason = c.String(),
                        ApprovedAmount = c.Decimal(precision: 18, scale: 2),
                        Notes = c.String(),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Merchant", t => t.MerchantId)
                .ForeignKey("dbo.PurchaseOrders", t => t.OrderId)
                .Index(t => t.OrderId)
                .Index(t => t.MerchantId);
            
            CreateTable(
                "dbo.PurchaseOrders",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        OrderNumber = c.String(nullable: false, maxLength: 50),
                        MerchantId = c.Int(nullable: false),
                        TotalAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        PaymentMethod = c.String(nullable: false, maxLength: 50),
                        Status = c.String(nullable: false, maxLength: 50),
                        OrderDate = c.DateTime(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                        FinancingRequest_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.FinancingRequests", t => t.FinancingRequest_Id)
                .ForeignKey("dbo.Merchant", t => t.MerchantId, cascadeDelete: true)
                .Index(t => t.MerchantId)
                .Index(t => t.FinancingRequest_Id);
            
            CreateTable(
                "dbo.SupplierSplits",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        OrderId = c.Int(nullable: false),
                        SupplierId = c.Int(nullable: false),
                        SupplierName = c.String(nullable: false, maxLength: 255),
                        SupplierCode = c.String(nullable: false, maxLength: 50),
                        Amount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        ItemDescription = c.String(),
                        Quantity = c.Int(),
                        UnitPrice = c.Decimal(precision: 18, scale: 2),
                        IsPaid = c.Boolean(nullable: false),
                        PaymentDate = c.DateTime(),
                        TransactionReference = c.String(maxLength: 100),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.PurchaseOrders", t => t.OrderId)
                .ForeignKey("dbo.Suppliers", t => t.SupplierId)
                .Index(t => t.OrderId)
                .Index(t => t.SupplierId);
            
            CreateTable(
                "dbo.Suppliers",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.Int(nullable: false),
                        SupplierCode = c.String(nullable: false, maxLength: 50),
                        BusinessRegistration = c.String(maxLength: 100),
                        KRA_PIN = c.String(maxLength: 50),
                        BusinessCategory = c.String(maxLength: 100),
                        AverageOrderValue = c.Decimal(precision: 18, scale: 2),
                        IsVerifiedSupplier = c.Boolean(nullable: false),
                        Rating = c.Decimal(precision: 18, scale: 2),
                        TotalSales = c.Decimal(nullable: false, precision: 18, scale: 2),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Users", t => t.UserId)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.LoanTransactions",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        OrderId = c.Int(),
                        MerchantId = c.Int(nullable: false),
                        TransactionType = c.String(nullable: false, maxLength: 50),
                        Amount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        PrincipalAmount = c.Decimal(precision: 18, scale: 2),
                        InterestAmount = c.Decimal(precision: 18, scale: 2),
                        FeeAmount = c.Decimal(precision: 18, scale: 2),
                        BalanceBefore = c.Decimal(nullable: false, precision: 18, scale: 2),
                        BalanceAfter = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Status = c.String(nullable: false, maxLength: 50),
                        TransactionReference = c.String(maxLength: 100),
                        LoopAccountId = c.String(maxLength: 255),
                        LoopWalletId = c.String(maxLength: 255),
                        Notes = c.String(),
                        SettlementDate = c.DateTime(),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Merchant", t => t.MerchantId)
                .ForeignKey("dbo.PurchaseOrders", t => t.OrderId)
                .Index(t => t.OrderId)
                .Index(t => t.MerchantId);
            
            CreateTable(
                "dbo.SweepConfigurations",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MerchantId = c.Int(nullable: false),
                        FixedPercentage = c.Decimal(precision: 18, scale: 2),
                        MinimumBalanceThreshold = c.Decimal(precision: 18, scale: 2),
                        MaximumSweepAmount = c.Decimal(precision: 18, scale: 2),
                        IsActive = c.Boolean(nullable: false),
                        Notes = c.String(),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Merchant", t => t.MerchantId)
                .Index(t => t.MerchantId);
            
            CreateTable(
                "dbo.CashFlowForecasts",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MerchantId = c.Int(nullable: false),
                        DaysForecast = c.Int(nullable: false),
                        ProjectedIncome = c.Decimal(nullable: false, precision: 18, scale: 2),
                        ProjectedExpenses = c.Decimal(nullable: false, precision: 18, scale: 2),
                        ProjectedBalance = c.Decimal(nullable: false, precision: 18, scale: 2),
                        CurrentBalance = c.Decimal(nullable: false, precision: 18, scale: 2),
                        DeficitAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        SurplusAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        ForecastDate = c.DateTime(nullable: false),
                        Status = c.String(nullable: false, maxLength: 50),
                        Notes = c.String(),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Merchant", t => t.MerchantId)
                .Index(t => t.MerchantId);
            
            CreateTable(
                "dbo.DelinquencyMonitorings",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MerchantId = c.Int(nullable: false),
                        DaysOverdue = c.Int(nullable: false),
                        OutstandingAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        InterestAccrued = c.Decimal(nullable: false, precision: 18, scale: 2),
                        PenaltyCharges = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Status = c.String(nullable: false, maxLength: 50),
                        RiskCategory = c.String(maxLength: 20),
                        LastPaymentDate = c.DateTime(),
                        NextFollowUpDate = c.DateTime(),
                        Notes = c.String(),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Merchant", t => t.MerchantId)
                .Index(t => t.MerchantId);
            
            CreateTable(
                "dbo.InvestmentRecommendations",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MerchantId = c.Int(nullable: false),
                        InvestmentType = c.String(nullable: false, maxLength: 50),
                        ProductName = c.String(maxLength: 100),
                        RecommendedAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        InterestRate = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TermDays = c.Int(nullable: false),
                        Liquidity = c.String(maxLength: 20),
                        RiskLevel = c.String(nullable: false, maxLength: 20),
                        Status = c.String(maxLength: 50),
                        RecommendationDate = c.DateTime(),
                        ExpiryDate = c.DateTime(),
                        Notes = c.String(),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Merchant", t => t.MerchantId)
                .Index(t => t.MerchantId);
            
            CreateTable(
                "dbo.Notifications",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.Int(nullable: false),
                        Type = c.String(nullable: false, maxLength: 50),
                        Title = c.String(nullable: false, maxLength: 255),
                        Message = c.String(nullable: false),
                        IsRead = c.Boolean(nullable: false),
                        Link = c.String(),
                        Priority = c.String(nullable: false, maxLength: 20),
                        SentAt = c.DateTime(nullable: false),
                        ReadAt = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Users", t => t.UserId)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.AspNetRoles",
                c => new
                    {
                        Id = c.String(nullable: false, maxLength: 128),
                        Name = c.String(nullable: false, maxLength: 256),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Name, unique: true, name: "RoleNameIndex");
            
            CreateTable(
                "dbo.AspNetUserRoles",
                c => new
                    {
                        UserId = c.String(nullable: false, maxLength: 128),
                        RoleId = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => new { t.UserId, t.RoleId })
                .ForeignKey("dbo.AspNetRoles", t => t.RoleId, cascadeDelete: true)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId)
                .Index(t => t.RoleId);
            
            CreateTable(
                "dbo.SettlementBatches",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        BatchNumber = c.String(nullable: false, maxLength: 50),
                        OrderId = c.Int(nullable: false),
                        TotalAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        SupplierCount = c.Int(nullable: false),
                        Status = c.String(nullable: false, maxLength: 50),
                        HoldingAccountId = c.String(maxLength: 255),
                        SettlementDate = c.DateTime(),
                        CompletedAt = c.DateTime(),
                        ErrorMessage = c.String(),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.PurchaseOrders", t => t.OrderId, cascadeDelete: true)
                .Index(t => t.OrderId);
            
            CreateTable(
                "dbo.SweepHistories",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MerchantId = c.Int(nullable: false),
                        SweepAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        SweepPercentage = c.Decimal(nullable: false, precision: 18, scale: 2),
                        BalanceBefore = c.Decimal(nullable: false, precision: 18, scale: 2),
                        BalanceAfter = c.Decimal(nullable: false, precision: 18, scale: 2),
                        LoanBalanceBefore = c.Decimal(nullable: false, precision: 18, scale: 2),
                        LoanBalanceAfter = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Status = c.String(nullable: false, maxLength: 50),
                        TransactionReference = c.String(maxLength: 100),
                        SweepDate = c.DateTime(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Merchant", t => t.MerchantId)
                .Index(t => t.MerchantId);
            
            CreateTable(
                "dbo.SystemSettings",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SettingKey = c.String(nullable: false, maxLength: 100),
                        SettingValue = c.String(nullable: false),
                        DataType = c.String(nullable: false, maxLength: 20),
                        Description = c.String(maxLength: 255),
                        IsEditable = c.Boolean(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.TrustChainRecords",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        OrderId = c.Int(nullable: false),
                        EventType = c.String(nullable: false, maxLength: 50),
                        EventData = c.String(nullable: false),
                        Hash = c.String(nullable: false, maxLength: 255),
                        PreviousHash = c.String(maxLength: 255),
                        VerifiedBy = c.Int(),
                        VerificationStatus = c.String(nullable: false, maxLength: 50),
                        VerificationDate = c.DateTime(),
                        IsTampered = c.Boolean(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.PurchaseOrders", t => t.OrderId)
                .ForeignKey("dbo.Users", t => t.VerifiedBy)
                .Index(t => t.OrderId)
                .Index(t => t.VerifiedBy);
            
            CreateTable(
                "dbo.AspNetUsers",
                c => new
                    {
                        Id = c.String(nullable: false, maxLength: 128),
                        Email = c.String(maxLength: 256),
                        EmailConfirmed = c.Boolean(nullable: false),
                        PasswordHash = c.String(),
                        SecurityStamp = c.String(),
                        PhoneNumber = c.String(),
                        PhoneNumberConfirmed = c.Boolean(nullable: false),
                        TwoFactorEnabled = c.Boolean(nullable: false),
                        LockoutEndDateUtc = c.DateTime(),
                        LockoutEnabled = c.Boolean(nullable: false),
                        AccessFailedCount = c.Int(nullable: false),
                        UserName = c.String(nullable: false, maxLength: 256),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.UserName, unique: true, name: "UserNameIndex");
            
            CreateTable(
                "dbo.AspNetUserClaims",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.String(nullable: false, maxLength: 128),
                        ClaimType = c.String(),
                        ClaimValue = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.AspNetUserLogins",
                c => new
                    {
                        LoginProvider = c.String(nullable: false, maxLength: 128),
                        ProviderKey = c.String(nullable: false, maxLength: 128),
                        UserId = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => new { t.LoginProvider, t.ProviderKey, t.UserId })
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AspNetUserRoles", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserLogins", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserClaims", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.TrustChainRecords", "VerifiedBy", "dbo.Users");
            DropForeignKey("dbo.TrustChainRecords", "OrderId", "dbo.PurchaseOrders");
            DropForeignKey("dbo.SweepHistories", "MerchantId", "dbo.Merchant");
            DropForeignKey("dbo.SettlementBatches", "OrderId", "dbo.PurchaseOrders");
            DropForeignKey("dbo.AspNetUserRoles", "RoleId", "dbo.AspNetRoles");
            DropForeignKey("dbo.Notifications", "UserId", "dbo.Users");
            DropForeignKey("dbo.InvestmentRecommendations", "MerchantId", "dbo.Merchant");
            DropForeignKey("dbo.DelinquencyMonitorings", "MerchantId", "dbo.Merchant");
            DropForeignKey("dbo.CashFlowForecasts", "MerchantId", "dbo.Merchant");
            DropForeignKey("dbo.AuditLogs", "UserId", "dbo.Users");
            DropForeignKey("dbo.Users", "SupplierProfile_Id", "dbo.Suppliers");
            DropForeignKey("dbo.Users", "MerchantProfile_Id", "dbo.Merchant");
            DropForeignKey("dbo.Merchant", "UserId", "dbo.Users");
            DropForeignKey("dbo.Merchant", "SweepConfiguration_Id", "dbo.SweepConfigurations");
            DropForeignKey("dbo.SweepConfigurations", "MerchantId", "dbo.Merchant");
            DropForeignKey("dbo.LoanTransactions", "OrderId", "dbo.PurchaseOrders");
            DropForeignKey("dbo.LoanTransactions", "MerchantId", "dbo.Merchant");
            DropForeignKey("dbo.FinancingRequests", "OrderId", "dbo.PurchaseOrders");
            DropForeignKey("dbo.SupplierSplits", "SupplierId", "dbo.Suppliers");
            DropForeignKey("dbo.Suppliers", "UserId", "dbo.Users");
            DropForeignKey("dbo.SupplierSplits", "OrderId", "dbo.PurchaseOrders");
            DropForeignKey("dbo.PurchaseOrders", "MerchantId", "dbo.Merchant");
            DropForeignKey("dbo.PurchaseOrders", "FinancingRequest_Id", "dbo.FinancingRequests");
            DropForeignKey("dbo.FinancingRequests", "MerchantId", "dbo.Merchant");
            DropForeignKey("dbo.Merchant", "CreditLimit_Id", "dbo.CreditLimits");
            DropForeignKey("dbo.CreditLimits", "MerchantId", "dbo.Merchant");
            DropForeignKey("dbo.Users", "LoopAccount_Id", "dbo.LoopAccounts");
            DropForeignKey("dbo.LoopAccounts", "UserId", "dbo.Users");
            DropIndex("dbo.AspNetUserLogins", new[] { "UserId" });
            DropIndex("dbo.AspNetUserClaims", new[] { "UserId" });
            DropIndex("dbo.AspNetUsers", "UserNameIndex");
            DropIndex("dbo.TrustChainRecords", new[] { "VerifiedBy" });
            DropIndex("dbo.TrustChainRecords", new[] { "OrderId" });
            DropIndex("dbo.SweepHistories", new[] { "MerchantId" });
            DropIndex("dbo.SettlementBatches", new[] { "OrderId" });
            DropIndex("dbo.AspNetUserRoles", new[] { "RoleId" });
            DropIndex("dbo.AspNetUserRoles", new[] { "UserId" });
            DropIndex("dbo.AspNetRoles", "RoleNameIndex");
            DropIndex("dbo.Notifications", new[] { "UserId" });
            DropIndex("dbo.InvestmentRecommendations", new[] { "MerchantId" });
            DropIndex("dbo.DelinquencyMonitorings", new[] { "MerchantId" });
            DropIndex("dbo.CashFlowForecasts", new[] { "MerchantId" });
            DropIndex("dbo.SweepConfigurations", new[] { "MerchantId" });
            DropIndex("dbo.LoanTransactions", new[] { "MerchantId" });
            DropIndex("dbo.LoanTransactions", new[] { "OrderId" });
            DropIndex("dbo.Suppliers", new[] { "UserId" });
            DropIndex("dbo.SupplierSplits", new[] { "SupplierId" });
            DropIndex("dbo.SupplierSplits", new[] { "OrderId" });
            DropIndex("dbo.PurchaseOrders", new[] { "FinancingRequest_Id" });
            DropIndex("dbo.PurchaseOrders", new[] { "MerchantId" });
            DropIndex("dbo.FinancingRequests", new[] { "MerchantId" });
            DropIndex("dbo.FinancingRequests", new[] { "OrderId" });
            DropIndex("dbo.CreditLimits", new[] { "MerchantId" });
            DropIndex("dbo.Merchant", new[] { "SweepConfiguration_Id" });
            DropIndex("dbo.Merchant", new[] { "CreditLimit_Id" });
            DropIndex("dbo.Merchant", new[] { "UserId" });
            DropIndex("dbo.LoopAccounts", new[] { "UserId" });
            DropIndex("dbo.Users", new[] { "SupplierProfile_Id" });
            DropIndex("dbo.Users", new[] { "MerchantProfile_Id" });
            DropIndex("dbo.Users", new[] { "LoopAccount_Id" });
            DropIndex("dbo.AuditLogs", new[] { "UserId" });
            DropTable("dbo.AspNetUserLogins");
            DropTable("dbo.AspNetUserClaims");
            DropTable("dbo.AspNetUsers");
            DropTable("dbo.TrustChainRecords");
            DropTable("dbo.SystemSettings");
            DropTable("dbo.SweepHistories");
            DropTable("dbo.SettlementBatches");
            DropTable("dbo.AspNetUserRoles");
            DropTable("dbo.AspNetRoles");
            DropTable("dbo.Notifications");
            DropTable("dbo.InvestmentRecommendations");
            DropTable("dbo.DelinquencyMonitorings");
            DropTable("dbo.CashFlowForecasts");
            DropTable("dbo.SweepConfigurations");
            DropTable("dbo.LoanTransactions");
            DropTable("dbo.Suppliers");
            DropTable("dbo.SupplierSplits");
            DropTable("dbo.PurchaseOrders");
            DropTable("dbo.FinancingRequests");
            DropTable("dbo.CreditLimits");
            DropTable("dbo.Merchant");
            DropTable("dbo.LoopAccounts");
            DropTable("dbo.Users");
            DropTable("dbo.AuditLogs");
        }
    }
}
