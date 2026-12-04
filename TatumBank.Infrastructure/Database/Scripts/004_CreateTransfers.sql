Use TatumBank;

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