Use TatumBank;
GO 

DROP TABLE IF EXISTS ProviderSettings;

GO
CREATE TABLE ProviderSettings
(
    BillType               INT        NOT NULL      PRIMARY KEY,
    ActiveProvider   INT              NOT NULL CHECK (ActiveProvider IN (1, 2)),
);
GO 

INSERT INTO ProviderSettings (BillType, ActiveProvider)
VALUES
    (1, 1),
    (2, 1);
