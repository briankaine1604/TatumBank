Use TatumBank;

CREATE TABLE ProviderSwitchLog
(
    Id           UNIQUEIDENTIFIER PRIMARY KEY,
    AdminId      UNIQUEIDENTIFIER NOT NULL,
    FromProvider INT              NOT NULL CHECK (FromProvider IN (1, 2)),
    ToProvider   INT              NOT NULL CHECK (ToProvider IN (1, 2)),
    SwitchedAt   DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),
    FOREIGN KEY (AdminId) REFERENCES Admins(Id)
);