Use TatumBank;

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