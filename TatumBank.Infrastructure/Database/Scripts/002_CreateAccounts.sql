Use TatumBank;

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