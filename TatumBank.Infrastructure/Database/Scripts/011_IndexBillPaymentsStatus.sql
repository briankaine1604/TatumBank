USE TatumBank;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_BillPayments_Status_CreatedAt')
CREATE INDEX IX_BillPayments_Status_CreatedAt
    ON BillPayments (Status, CreatedAt);