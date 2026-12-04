Use TatumBank;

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