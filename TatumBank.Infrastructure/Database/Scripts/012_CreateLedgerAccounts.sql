USE TatumBank;
GO

IF OBJECT_ID('LedgerAccounts') IS NULL
CREATE TABLE LedgerAccounts
(
    Id        UNIQUEIDENTIFIER PRIMARY KEY,
    Code      VARCHAR(30)      NOT NULL UNIQUE,
    Name      NVARCHAR(100)    NOT NULL,
    Balance   DECIMAL(18, 2)   NOT NULL DEFAULT 0 CHECK (Balance >= 0),
    CreatedAt DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME()
);
GO
IF OBJECT_ID('LedgerEntries') IS NULL
CREATE TABLE LedgerEntries
(
    Id              UNIQUEIDENTIFIER PRIMARY KEY,
    LedgerAccountId UNIQUEIDENTIFIER NOT NULL,
    Type            INT              NOT NULL CHECK (Type IN (1, 2)),
    Category        INT              NOT NULL CHECK (Category IN (1, 2, 3, 4, 5)),
    Amount          DECIMAL(18, 2)   NOT NULL CHECK (Amount > 0),
    BalanceAfter    DECIMAL(18, 2)   NOT NULL CHECK (BalanceAfter >= 0),
    Reference       VARCHAR(40)      NOT NULL UNIQUE,
    Description     NVARCHAR(255)    NULL,
    BillPaymentId   UNIQUEIDENTIFIER NULL,
    CreatedAt       DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),
    FOREIGN KEY (LedgerAccountId) REFERENCES LedgerAccounts(Id),
    FOREIGN KEY (BillPaymentId)   REFERENCES BillPayments(Id)
);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_LedgerEntries_Account_CreatedAt')
CREATE INDEX IX_LedgerEntries_Account_CreatedAt
    ON LedgerEntries (LedgerAccountId, CreatedAt DESC);
GO

-- One collection account per provider.
IF NOT EXISTS (SELECT 1 FROM LedgerAccounts WHERE Code = 'COLL-VTPASS')
    INSERT INTO LedgerAccounts (Id, Code, Name) VALUES (NEWID(), 'COLL-VTPASS', 'VTpass bill payments collection');

IF NOT EXISTS (SELECT 1 FROM LedgerAccounts WHERE Code = 'COLL-CORALPAY')
    INSERT INTO LedgerAccounts (Id, Code, Name) VALUES (NEWID(), 'COLL-CORALPAY', 'CoralPay bill payments collection');
GO