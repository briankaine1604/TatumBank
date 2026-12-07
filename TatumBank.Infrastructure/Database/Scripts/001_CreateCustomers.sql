
Use TatumBank;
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