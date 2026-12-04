Use TatumBank;

CREATE TABLE ProviderSettings
(
    Id               INT              PRIMARY KEY CHECK (Id = 1),
    ActiveProvider   INT              NOT NULL CHECK (ActiveProvider IN (1, 2)),
    UpdatedByAdminId UNIQUEIDENTIFIER NULL,
    UpdatedAt        DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),
    FOREIGN KEY (UpdatedByAdminId) REFERENCES Admins(Id)
);

INSERT INTO ProviderSettings (Id, ActiveProvider) VALUES (1, 1);