-- For development only

IF NOT EXISTS (SELECT 1 FROM Admins WHERE Email = 'admin@tatumbank.dev')
BEGIN
	INSERT INTO Admins(Id, Email, PasswordHash)
	VALUES (NEWID(), 'admin@tatumbank.dev', '$2a$11$f7sPy0.CTNN5Fe4AEqXlEe6hwzAkNFKIwu8adfwG5JnjduoRsIBjO');
END