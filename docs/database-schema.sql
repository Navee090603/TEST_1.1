-- Core tables with key security and fintech constraints.
CREATE TABLE Categories (
  Id UNIQUEIDENTIFIER PRIMARY KEY,
  Name NVARCHAR(120) NOT NULL,
  IsDeleted BIT NOT NULL DEFAULT 0,
  CreatedOnUtc DATETIME2 NOT NULL,
  ModifiedOnUtc DATETIME2 NULL,
  RowVersion ROWVERSION
);

CREATE TABLE Products (
  Id UNIQUEIDENTIFIER PRIMARY KEY,
  CategoryId UNIQUEIDENTIFIER NOT NULL FOREIGN KEY REFERENCES Categories(Id),
  Name NVARCHAR(160) NOT NULL,
  Description NVARCHAR(1000) NULL,
  Price DECIMAL(18,2) NOT NULL,
  Stock INT NOT NULL,
  LowStockThreshold INT NOT NULL DEFAULT 5,
  IsDeleted BIT NOT NULL DEFAULT 0,
  CreatedOnUtc DATETIME2 NOT NULL,
  ModifiedOnUtc DATETIME2 NULL,
  RowVersion ROWVERSION
);
CREATE INDEX IX_Products_Name_IsDeleted ON Products(Name, IsDeleted);

CREATE TABLE Orders (
  Id UNIQUEIDENTIFIER PRIMARY KEY,
  UserId UNIQUEIDENTIFIER NOT NULL,
  Status INT NOT NULL,
  Subtotal DECIMAL(18,2) NOT NULL,
  Tax DECIMAL(18,2) NOT NULL,
  ShippingFee DECIMAL(18,2) NOT NULL,
  Discount DECIMAL(18,2) NOT NULL,
  TotalAmount DECIMAL(18,2) NOT NULL,
  IsDeleted BIT NOT NULL DEFAULT 0,
  CreatedOnUtc DATETIME2 NOT NULL,
  ModifiedOnUtc DATETIME2 NULL,
  RowVersion ROWVERSION
);

CREATE TABLE OrderItems (
  Id UNIQUEIDENTIFIER PRIMARY KEY,
  OrderId UNIQUEIDENTIFIER NOT NULL FOREIGN KEY REFERENCES Orders(Id),
  ProductId UNIQUEIDENTIFIER NOT NULL FOREIGN KEY REFERENCES Products(Id),
  Quantity INT NOT NULL,
  UnitPrice DECIMAL(18,2) NOT NULL,
  IsDeleted BIT NOT NULL DEFAULT 0,
  CreatedOnUtc DATETIME2 NOT NULL,
  ModifiedOnUtc DATETIME2 NULL,
  RowVersion ROWVERSION
);

CREATE TABLE Payments (
  Id UNIQUEIDENTIFIER PRIMARY KEY,
  OrderId UNIQUEIDENTIFIER NOT NULL FOREIGN KEY REFERENCES Orders(Id),
  Provider NVARCHAR(50) NOT NULL,
  ProviderOrderId NVARCHAR(120) NOT NULL,
  IdempotencyKey NVARCHAR(120) NOT NULL UNIQUE,
  Status INT NOT NULL,
  Amount DECIMAL(18,2) NOT NULL,
  ProviderSignature NVARCHAR(260) NULL,
  IsDeleted BIT NOT NULL DEFAULT 0,
  CreatedOnUtc DATETIME2 NOT NULL,
  ModifiedOnUtc DATETIME2 NULL,
  RowVersion ROWVERSION
);

CREATE TABLE CreditCardApplications (
  Id UNIQUEIDENTIFIER PRIMARY KEY,
  UserId UNIQUEIDENTIFIER NOT NULL,
  Pan NVARCHAR(12) NOT NULL,
  Aadhaar NVARCHAR(16) NOT NULL,
  AnnualIncome DECIMAL(18,2) NOT NULL,
  EmploymentType NVARCHAR(80) NOT NULL,
  RiskScore INT NOT NULL,
  Status INT NOT NULL,
  AdminRemarks NVARCHAR(500) NULL,
  IsDeleted BIT NOT NULL DEFAULT 0,
  CreatedOnUtc DATETIME2 NOT NULL,
  ModifiedOnUtc DATETIME2 NULL,
  RowVersion ROWVERSION
);
CREATE INDEX IX_CreditCardApplications_Pan ON CreditCardApplications(Pan);

CREATE TABLE CreditCards (
  Id UNIQUEIDENTIFIER PRIMARY KEY,
  UserId UNIQUEIDENTIFIER NOT NULL,
  CardType INT NOT NULL,
  EncryptedCardNumber NVARCHAR(400) NOT NULL,
  Last4 NVARCHAR(4) NOT NULL,
  EncryptedCvv NVARCHAR(400) NOT NULL,
  ExpiryDate DATE NOT NULL,
  CreditLimit DECIMAL(18,2) NOT NULL,
  AvailableLimit DECIMAL(18,2) NOT NULL,
  Status INT NOT NULL,
  FailedPinAttempts INT NOT NULL DEFAULT 0,
  IsDeleted BIT NOT NULL DEFAULT 0,
  CreatedOnUtc DATETIME2 NOT NULL,
  ModifiedOnUtc DATETIME2 NULL,
  RowVersion ROWVERSION
);

-- Additional required tables (same audit + soft delete + rowversion):
-- Cart, CreditTransactions, CreditStatements, CreditRepayments,
-- InterestConfigurations, FraudLogs, AuditLogs, EmailTokens, PasswordResetTokens.
