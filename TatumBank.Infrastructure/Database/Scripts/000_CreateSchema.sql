IF DB_ID('TatumBank') IS NULL
BEGIN
    CREATE DATABASE TatumBank;
END
GO

USE TatumBank;
GO

CREATE TABLE Customers
(
    Id                  UNIQUEIDENTIFIER PRIMARY KEY,
    Email               NVARCHAR(255) NOT NULL UNIQUE,
    FirstName           NVARCHAR(100) NOT NULL,
    LastName            NVARCHAR(100) NOT NULL,
    PhoneNumber         VARCHAR(20)   NOT NULL,
    PasswordHash        NVARCHAR(200) NOT NULL,
    FailedLoginAttempts INT           NOT NULL DEFAULT 0,
    LockedUntil         DATETIME2     NULL,
    LastFailedAttempt   DATETIME2     NULL,
    CreatedAt           DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME()
);
GO

CREATE TABLE Accounts
(
    Id            UNIQUEIDENTIFIER PRIMARY KEY,
    AccountNumber VARCHAR(20)      NOT NULL UNIQUE,
    CustomerId    UNIQUEIDENTIFIER NOT NULL,
    Balance       DECIMAL(18, 2)   NOT NULL DEFAULT 0 CHECK (Balance >= 0),
    Status        INT              NOT NULL DEFAULT 1 CHECK (Status IN (1, 2, 3)),
    CreatedAt     DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),
    FOREIGN KEY (CustomerId) REFERENCES Customers(Id)
);
GO

CREATE TABLE Admins
(
    Id           UNIQUEIDENTIFIER PRIMARY KEY,
    Email        NVARCHAR(255) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(200) NOT NULL,
    CreatedAt    DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME(),
    DisabledAt   DATETIME2     NULL
);
GO

CREATE TABLE Transfers
(
    Id                    UNIQUEIDENTIFIER PRIMARY KEY,
    SenderAccountId       UNIQUEIDENTIFIER NOT NULL,
    ReceiverAccountNumber VARCHAR(20)      NOT NULL,
    Amount                DECIMAL(18, 2)   NOT NULL CHECK (Amount > 0),
    Status                INT              NOT NULL DEFAULT 1 CHECK (Status IN (1, 2, 3)),
    ClientReference       VARCHAR(40)      NOT NULL,
    Description           NVARCHAR(255)    NULL,
    CreatedAt             DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),
    FOREIGN KEY (SenderAccountId) REFERENCES Accounts(Id)
);

CREATE UNIQUE INDEX UX_Transfers_Sender_ClientReference
    ON Transfers (SenderAccountId, ClientReference);
GO

CREATE TABLE BillPayments
(
    Id                UNIQUEIDENTIFIER PRIMARY KEY,
    AccountId         UNIQUEIDENTIFIER NOT NULL,
    BillType          INT              NOT NULL CHECK (BillType IN (1, 2)),
    Provider          INT              NOT NULL CHECK (Provider IN (1, 2)),
    Network           INT              NOT NULL CHECK (Network IN (1, 2, 3, 4)),
    PhoneNumber       VARCHAR(20)      NOT NULL,
    DataPlanCode      VARCHAR(50)      NULL,
    Amount            DECIMAL(18, 2)   NOT NULL CHECK (Amount > 0),
    Status            INT              NOT NULL DEFAULT 1 CHECK (Status IN (1, 2, 3, 4)),
    RequestId         VARCHAR(40)      NOT NULL UNIQUE,
    ClientReference   VARCHAR(40)      NOT NULL,
    ProviderReference VARCHAR(100)     NULL,
    ProviderMessage   NVARCHAR(500)    NULL,
    CreatedAt         DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAt         DATETIME2        NULL,
    FOREIGN KEY (AccountId) REFERENCES Accounts(Id)
);

CREATE UNIQUE INDEX UX_BillPayments_Account_ClientReference
    ON BillPayments (AccountId, ClientReference);
GO

CREATE TABLE Transactions
(
    Id            UNIQUEIDENTIFIER PRIMARY KEY,
    AccountId     UNIQUEIDENTIFIER NOT NULL,
    Type          INT              NOT NULL CHECK (Type IN (1, 2)),
    Category      INT              NOT NULL CHECK (Category IN (1, 2, 3, 4, 5)),
    Amount        DECIMAL(18, 2)   NOT NULL CHECK (Amount > 0),
    BalanceAfter  DECIMAL(18, 2)   NOT NULL CHECK (BalanceAfter >= 0),
    Reference     VARCHAR(40)      NOT NULL UNIQUE,
    Description   NVARCHAR(255)    NULL,
    TransferId    UNIQUEIDENTIFIER NULL,
    BillPaymentId UNIQUEIDENTIFIER NULL,
    CreatedAt     DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),
    FOREIGN KEY (AccountId)     REFERENCES Accounts(Id),
    FOREIGN KEY (TransferId)    REFERENCES Transfers(Id),
    FOREIGN KEY (BillPaymentId) REFERENCES BillPayments(Id),
    CONSTRAINT CK_Transactions_OneSource
        CHECK (TransferId IS NULL OR BillPaymentId IS NULL)
);

CREATE INDEX IX_Transactions_AccountId_CreatedAt
    ON Transactions (AccountId, CreatedAt DESC);
GO

CREATE TABLE ProviderSwitchLog
(
    Id           UNIQUEIDENTIFIER PRIMARY KEY,
    AdminId      UNIQUEIDENTIFIER NOT NULL,
    BillType     INT              NOT NULL CHECK (BillType IN (1, 2)),
    FromProvider INT              NOT NULL CHECK (FromProvider IN (1, 2)),
    ToProvider   INT              NOT NULL CHECK (ToProvider IN (1, 2)),
    SwitchedAt   DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),
    FOREIGN KEY (AdminId) REFERENCES Admins(Id),
    CHECK (FromProvider <> ToProvider)
);
GO

CREATE TABLE ProviderSettings
(
    BillType       INT NOT NULL PRIMARY KEY CHECK (BillType IN (1, 2)),
    ActiveProvider INT NOT NULL CHECK (ActiveProvider IN (1, 2))
);

INSERT INTO ProviderSettings (BillType, ActiveProvider)
VALUES
    (1, 1),  
    (2, 1); 
GO

IF NOT EXISTS (SELECT 1 FROM Admins WHERE Email = 'admin@tatumbank.dev')
BEGIN
	INSERT INTO Admins(Id, Email, PasswordHash)
	VALUES (NEWID(), 'admin@tatumbank.dev', '$2a$11$f7sPy0.CTNN5Fe4AEqXlEe6hwzAkNFKIwu8adfwG5JnjduoRsIBjO');
END

GO
CREATE TABLE AccountStatusLog 
(
	Id UNIQUEIDENTIFIER PRIMARY KEY,
	AccountId UNIQUEIDENTIFIER NOT NULL,
	AdminId UNIQUEIDENTIFIER NOT NULL,
	FromStatus INT NOT NULL CHECK (FromStatus IN (1, 2, 3)),
	ToStatus INT NOT NULL CHECK (ToStatus IN(1, 2, 3)),
	ChangedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
	FOREIGN KEY (AccountId) references Accounts(Id),
	FOREIGN KEY (AdminId) references Admins(Id)
);
GO
CREATE INDEX IX_BillPayments_Status_CreatedAt
    ON BillPayments (Status, CreatedAt);
GO

CREATE TABLE LedgerAccounts
(
    Id        UNIQUEIDENTIFIER PRIMARY KEY,
    Code      VARCHAR(30)      NOT NULL UNIQUE,
    Name      NVARCHAR(100)    NOT NULL,
    Balance   DECIMAL(18, 2)   NOT NULL DEFAULT 0 CHECK (Balance >= 0),
    CreatedAt DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME()
);
GO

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

CREATE INDEX IX_LedgerEntries_Account_CreatedAt
    ON LedgerEntries (LedgerAccountId, CreatedAt DESC);
GO

INSERT INTO LedgerAccounts (Id, Code, Name)
VALUES
    (NEWID(), 'COLL-VTPASS', 'VTpass bill payments collection'),
    (NEWID(), 'COLL-CORALPAY', 'CoralPay bill payments collection');
GO
