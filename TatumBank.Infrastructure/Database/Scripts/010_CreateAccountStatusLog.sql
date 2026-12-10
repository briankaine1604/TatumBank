Use TatumBank;
GO
IF (OBJECT_ID('AccountStatusLog') IS NULL)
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