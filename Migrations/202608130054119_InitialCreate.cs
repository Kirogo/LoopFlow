namespace LoopFlow.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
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
                        BuyerProfile_Id = c.Int(),
                        LoopAccount_Id = c.Int(),
                        SupplierProfile_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Buyers", t => t.BuyerProfile_Id)
                .ForeignKey("dbo.LoopAccounts", t => t.LoopAccount_Id)
                .ForeignKey("dbo.Suppliers", t => t.SupplierProfile_Id)
                .Index(t => t.BuyerProfile_Id)
                .Index(t => t.LoopAccount_Id)
                .Index(t => t.SupplierProfile_Id);
            
            CreateTable(
                "dbo.Buyers",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.Int(nullable: false),
                        BuyerCode = c.String(nullable: false, maxLength: 50),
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
                        BuyerId = c.Int(nullable: false),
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
                .ForeignKey("dbo.Buyers", t => t.BuyerId)
                .Index(t => t.BuyerId);
            
            CreateTable(
                "dbo.FinancingRequests",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        OrderId = c.Int(nullable: false),
                        BuyerId = c.Int(nullable: false),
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
                .ForeignKey("dbo.Buyers", t => t.BuyerId)
                .ForeignKey("dbo.PurchaseOrders", t => t.OrderId)
                .Index(t => t.OrderId)
                .Index(t => t.BuyerId);
            
            CreateTable(
                "dbo.PurchaseOrders",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        OrderNumber = c.String(nullable: false, maxLength: 50),
                        BuyerId = c.Int(nullable: false),
                        TotalAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        PaymentMethod = c.String(nullable: false, maxLength: 50),
                        Status = c.String(nullable: false, maxLength: 50),
                        OrderDate = c.DateTime(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                        FinancingRequest_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Buyers", t => t.BuyerId, cascadeDelete: true)
                .ForeignKey("dbo.FinancingRequests", t => t.FinancingRequest_Id)
                .Index(t => t.BuyerId)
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
                        BuyerId = c.Int(nullable: false),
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
                .ForeignKey("dbo.Buyers", t => t.BuyerId)
                .ForeignKey("dbo.PurchaseOrders", t => t.OrderId)
                .Index(t => t.OrderId)
                .Index(t => t.BuyerId);
            
            CreateTable(
                "dbo.SweepConfigurations",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        BuyerId = c.Int(nullable: false),
                        SweepType = c.String(nullable: false, maxLength: 50),
                        FixedPercentage = c.Decimal(precision: 18, scale: 2),
                        MinimumBalance = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Tier1Threshold = c.Decimal(precision: 18, scale: 2),
                        Tier1Percentage = c.Decimal(precision: 18, scale: 2),
                        Tier2Threshold = c.Decimal(precision: 18, scale: 2),
                        Tier2Percentage = c.Decimal(precision: 18, scale: 2),
                        Tier3Percentage = c.Decimal(precision: 18, scale: 2),
                        SweepFrequency = c.String(nullable: false, maxLength: 50),
                        IsActive = c.Boolean(nullable: false),
                        LastSweepDate = c.DateTime(),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Buyers", t => t.BuyerId)
                .Index(t => t.BuyerId);
            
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
                "dbo.CashFlowForecasts",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        BuyerId = c.Int(nullable: false),
                        ForecastDate = c.DateTime(nullable: false),
                        ProjectedInflow = c.Decimal(nullable: false, precision: 18, scale: 2),
                        ProjectedOutflow = c.Decimal(nullable: false, precision: 18, scale: 2),
                        NetCashFlow = c.Decimal(nullable: false, precision: 18, scale: 2),
                        ProjectedBalance = c.Decimal(nullable: false, precision: 18, scale: 2),
                        IsDeficit = c.Boolean(nullable: false),
                        DeficitAmount = c.Decimal(precision: 18, scale: 2),
                        SurplusAmount = c.Decimal(precision: 18, scale: 2),
                        ConfidenceLevel = c.Decimal(precision: 18, scale: 2),
                        PeriodType = c.String(nullable: false, maxLength: 20),
                        CreatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Buyers", t => t.BuyerId)
                .Index(t => t.BuyerId);
            
            CreateTable(
                "dbo.DelinquencyMonitoring",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        BuyerId = c.Int(nullable: false),
                        LoanTransactionId = c.Int(),
                        DaysPastDue = c.Int(nullable: false),
                        DelinquencyStage = c.String(nullable: false, maxLength: 50),
                        IsNonPerforming = c.Boolean(nullable: false),
                        LastActionDate = c.DateTime(),
                        CollectionsNotes = c.String(),
                        RecoveryStatus = c.String(maxLength: 50),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Buyers", t => t.BuyerId)
                .ForeignKey("dbo.LoanTransactions", t => t.LoanTransactionId)
                .Index(t => t.BuyerId)
                .Index(t => t.LoanTransactionId);
            
            CreateTable(
                "dbo.InvestmentRecommendations",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        BuyerId = c.Int(nullable: false),
                        ProductType = c.String(nullable: false, maxLength: 50),
                        ProductName = c.String(nullable: false, maxLength: 255),
                        Amount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Rate = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Tenor = c.String(nullable: false, maxLength: 50),
                        Liquidity = c.String(nullable: false, maxLength: 50),
                        RiskLevel = c.String(nullable: false, maxLength: 20),
                        Explanation = c.String(nullable: false),
                        Status = c.String(nullable: false, maxLength: 50),
                        AcceptedDate = c.DateTime(),
                        RejectedDate = c.DateTime(),
                        ExpiryDate = c.DateTime(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Buyers", t => t.BuyerId)
                .Index(t => t.BuyerId);
            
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
                "dbo.SweepHistory",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        BuyerId = c.Int(nullable: false),
                        SweepAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        SweepPercentage = c.Decimal(nullable: false, precision: 18, scale: 2),
                        BalanceBefore = c.Decimal(nullable: false, precision: 18, scale: 2),
                        BalanceAfter = c.Decimal(nullable: false, precision: 18, scale: 2),
                        LoanBalanceBefore = c.Decimal(nullable: false, precision: 18, scale: 2),
                        LoanBalanceAfter = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Status = c.String(nullable: false, maxLength: 50),
                        TransactionReference = c.String(maxLength: 100),
                        ErrorMessage = c.String(),
                        SweepDate = c.DateTime(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Buyers", t => t.BuyerId)
                .Index(t => t.BuyerId);
            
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
            DropForeignKey("dbo.SweepHistory", "BuyerId", "dbo.Buyers");
            DropForeignKey("dbo.SettlementBatches", "OrderId", "dbo.PurchaseOrders");
            DropForeignKey("dbo.AspNetUserRoles", "RoleId", "dbo.AspNetRoles");
            DropForeignKey("dbo.Notifications", "UserId", "dbo.Users");
            DropForeignKey("dbo.InvestmentRecommendations", "BuyerId", "dbo.Buyers");
            DropForeignKey("dbo.DelinquencyMonitoring", "LoanTransactionId", "dbo.LoanTransactions");
            DropForeignKey("dbo.DelinquencyMonitoring", "BuyerId", "dbo.Buyers");
            DropForeignKey("dbo.CashFlowForecasts", "BuyerId", "dbo.Buyers");
            DropForeignKey("dbo.AuditLogs", "UserId", "dbo.Users");
            DropForeignKey("dbo.Users", "SupplierProfile_Id", "dbo.Suppliers");
            DropForeignKey("dbo.Users", "LoopAccount_Id", "dbo.LoopAccounts");
            DropForeignKey("dbo.LoopAccounts", "UserId", "dbo.Users");
            DropForeignKey("dbo.Users", "BuyerProfile_Id", "dbo.Buyers");
            DropForeignKey("dbo.Buyers", "UserId", "dbo.Users");
            DropForeignKey("dbo.Buyers", "SweepConfiguration_Id", "dbo.SweepConfigurations");
            DropForeignKey("dbo.SweepConfigurations", "BuyerId", "dbo.Buyers");
            DropForeignKey("dbo.LoanTransactions", "OrderId", "dbo.PurchaseOrders");
            DropForeignKey("dbo.LoanTransactions", "BuyerId", "dbo.Buyers");
            DropForeignKey("dbo.FinancingRequests", "OrderId", "dbo.PurchaseOrders");
            DropForeignKey("dbo.SupplierSplits", "SupplierId", "dbo.Suppliers");
            DropForeignKey("dbo.Suppliers", "UserId", "dbo.Users");
            DropForeignKey("dbo.SupplierSplits", "OrderId", "dbo.PurchaseOrders");
            DropForeignKey("dbo.PurchaseOrders", "FinancingRequest_Id", "dbo.FinancingRequests");
            DropForeignKey("dbo.PurchaseOrders", "BuyerId", "dbo.Buyers");
            DropForeignKey("dbo.FinancingRequests", "BuyerId", "dbo.Buyers");
            DropForeignKey("dbo.Buyers", "CreditLimit_Id", "dbo.CreditLimits");
            DropForeignKey("dbo.CreditLimits", "BuyerId", "dbo.Buyers");
            DropIndex("dbo.AspNetUserLogins", new[] { "UserId" });
            DropIndex("dbo.AspNetUserClaims", new[] { "UserId" });
            DropIndex("dbo.AspNetUsers", "UserNameIndex");
            DropIndex("dbo.TrustChainRecords", new[] { "VerifiedBy" });
            DropIndex("dbo.TrustChainRecords", new[] { "OrderId" });
            DropIndex("dbo.SweepHistory", new[] { "BuyerId" });
            DropIndex("dbo.SettlementBatches", new[] { "OrderId" });
            DropIndex("dbo.AspNetUserRoles", new[] { "RoleId" });
            DropIndex("dbo.AspNetUserRoles", new[] { "UserId" });
            DropIndex("dbo.AspNetRoles", "RoleNameIndex");
            DropIndex("dbo.Notifications", new[] { "UserId" });
            DropIndex("dbo.InvestmentRecommendations", new[] { "BuyerId" });
            DropIndex("dbo.DelinquencyMonitoring", new[] { "LoanTransactionId" });
            DropIndex("dbo.DelinquencyMonitoring", new[] { "BuyerId" });
            DropIndex("dbo.CashFlowForecasts", new[] { "BuyerId" });
            DropIndex("dbo.LoopAccounts", new[] { "UserId" });
            DropIndex("dbo.SweepConfigurations", new[] { "BuyerId" });
            DropIndex("dbo.LoanTransactions", new[] { "BuyerId" });
            DropIndex("dbo.LoanTransactions", new[] { "OrderId" });
            DropIndex("dbo.Suppliers", new[] { "UserId" });
            DropIndex("dbo.SupplierSplits", new[] { "SupplierId" });
            DropIndex("dbo.SupplierSplits", new[] { "OrderId" });
            DropIndex("dbo.PurchaseOrders", new[] { "FinancingRequest_Id" });
            DropIndex("dbo.PurchaseOrders", new[] { "BuyerId" });
            DropIndex("dbo.FinancingRequests", new[] { "BuyerId" });
            DropIndex("dbo.FinancingRequests", new[] { "OrderId" });
            DropIndex("dbo.CreditLimits", new[] { "BuyerId" });
            DropIndex("dbo.Buyers", new[] { "SweepConfiguration_Id" });
            DropIndex("dbo.Buyers", new[] { "CreditLimit_Id" });
            DropIndex("dbo.Buyers", new[] { "UserId" });
            DropIndex("dbo.Users", new[] { "SupplierProfile_Id" });
            DropIndex("dbo.Users", new[] { "LoopAccount_Id" });
            DropIndex("dbo.Users", new[] { "BuyerProfile_Id" });
            DropIndex("dbo.AuditLogs", new[] { "UserId" });
            DropTable("dbo.AspNetUserLogins");
            DropTable("dbo.AspNetUserClaims");
            DropTable("dbo.AspNetUsers");
            DropTable("dbo.TrustChainRecords");
            DropTable("dbo.SystemSettings");
            DropTable("dbo.SweepHistory");
            DropTable("dbo.SettlementBatches");
            DropTable("dbo.AspNetUserRoles");
            DropTable("dbo.AspNetRoles");
            DropTable("dbo.Notifications");
            DropTable("dbo.InvestmentRecommendations");
            DropTable("dbo.DelinquencyMonitoring");
            DropTable("dbo.CashFlowForecasts");
            DropTable("dbo.LoopAccounts");
            DropTable("dbo.SweepConfigurations");
            DropTable("dbo.LoanTransactions");
            DropTable("dbo.Suppliers");
            DropTable("dbo.SupplierSplits");
            DropTable("dbo.PurchaseOrders");
            DropTable("dbo.FinancingRequests");
            DropTable("dbo.CreditLimits");
            DropTable("dbo.Buyers");
            DropTable("dbo.Users");
            DropTable("dbo.AuditLogs");
        }
    }
}
