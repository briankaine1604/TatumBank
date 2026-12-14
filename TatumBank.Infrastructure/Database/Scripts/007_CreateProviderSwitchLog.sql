USE TatumBank;
GO

DROP TABLE IF EXISTS ProviderSwitchLog;

GO
CREATE TABLE ProviderSwitchLog
(
    Id           UNIQUEIDENTIFIER PRIMARY KEY,
    AdminId      UNIQUEIDENTIFIER NOT NULL,
    BillType     INT NOT NULL CHECK (BillType IN (1, 2)),
    FromProvider INT NOT NULL CHECK (FromProvider IN (1, 2)),
    ToProvider   INT NOT NULL CHECK (ToProvider IN (1, 2)),
    SwitchedAt   DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),

    FOREIGN KEY (AdminId) REFERENCES Admins(Id),
    CHECK (FromProvider <> ToProvider)
);