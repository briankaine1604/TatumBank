
using Dapper;
using TatumBank.BLL.BillPayments.Interface;
using TatumBank.Domain.Entities;
using TatumBank.Domain.Enums;
using TatumBank.Infrastructure.Database;

namespace TatumBank.Infrastructure.Repositories
{
    public class BillPaymentRepository : IBillPaymentRepository
    {
        private readonly IDbSession _session;

        public BillPaymentRepository(IDbSession session)
        {
            _session = session;
        }

        public async Task AddAsync(BillPayment billPayment)
        {
            const string query = @"
                        INSERT INTO BillPayments
                            (Id, AccountId, BillType, Provider, Network, PhoneNumber, DataPlanCode, Amount, Status, RequestId, ClientReference, ProviderReference, ProviderMessage, CreatedAt)
                        VALUES
                            (@Id, @AccountId, @BillType, @Provider, @Network, @PhoneNumber, @DataPlanCode, @Amount, @Status, @RequestId, @ClientReference, @ProviderReference, @ProviderMessage, @CreatedAt)";

            await _session.Connection.ExecuteAsync(query, billPayment, _session.Transaction);
        }

        public async Task UpdateAsync(BillPayment payment)
        {
            const string query = @"
                        UPDATE BillPayments
                        SET Status = @Status,
                            ProviderReference = @ProviderReference,
                            ProviderMessage = @ProviderMessage,
                            UpdatedAt = SYSUTCDATETIME()
                        WHERE Id = @Id";

            await _session.Connection.ExecuteAsync(
                query, new { payment.Id, payment.Status, payment.ProviderReference, payment.ProviderMessage }, _session.Transaction);
        }

        public async Task<BillPayment?> GetByIdAsync(Guid id, Guid accountId)
        {
            const string query = "SELECT * FROM BillPayments WHERE Id = @Id AND AccountId = @AccountId";

            return await _session.Connection.QuerySingleOrDefaultAsync<BillPayment>(
                query, new { Id = id, AccountId = accountId }, _session.Transaction);
        }

        public async Task<BillPayment?> GetByClientReferenceAsync(string clientReference, Guid accountId)
        {
            const string query = "SELECT * FROM BillPayments WHERE ClientReference = @ClientReference AND AccountId = @AccountId";

            return await _session.Connection.QuerySingleOrDefaultAsync<BillPayment>(
                query, new { ClientReference = clientReference, AccountId = accountId }, _session.Transaction);
        }

        public async Task<BillPayment?> GetByRequestIdAsync(string requestId)
        {
            const string query = "SELECT * FROM BillPayments WHERE RequestId = @RequestId";

            return await _session.Connection.QuerySingleOrDefaultAsync<BillPayment>(
                query, new { RequestId = requestId }, _session.Transaction);
        }

        public async Task<IReadOnlyList<BillPayment>> GetByAccountIdAsync(Guid accountId, int pageNumber, int pageSize)
        {
            const string query = @"
                        SELECT * FROM BillPayments
                        WHERE AccountId = @AccountId
                        ORDER BY CreatedAt DESC
                        OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

            var payments = await _session.Connection.QueryAsync<BillPayment>(
                query, new { AccountId = accountId, Offset = (pageNumber - 1) * pageSize, PageSize = pageSize }, _session.Transaction);

            return payments.ToList();
        }

        public async Task<IReadOnlyList<BillPayment>> GetByStatusAsync(Guid accountId, BillPaymentStatus status, int pageNumber, int pageSize)
        {
            const string query = @"
                        SELECT * FROM BillPayments
                        WHERE AccountId = @AccountId AND Status = @Status
                        ORDER BY CreatedAt DESC
                        OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

            var payments = await _session.Connection.QueryAsync<BillPayment>(
                query, new { AccountId = accountId, Status = status, Offset = (pageNumber - 1) * pageSize, PageSize = pageSize }, _session.Transaction);

            return payments.ToList();
        }

        public async Task<IReadOnlyList<BillPayment>> GetOpenAsync(int limit)
        {
            const string query = @"
                        SELECT TOP (@Limit) * FROM BillPayments
                        WHERE Status IN (@Pending, @Unknown)
                          AND CreatedAt < DATEADD(MINUTE, -2, SYSUTCDATETIME())
                        ORDER BY CreatedAt";

            var payments = await _session.Connection.QueryAsync<BillPayment>(
                query,
                new { Limit = limit, Pending = BillPaymentStatus.Pending, Unknown = BillPaymentStatus.Unknown },
                _session.Transaction);

            return payments.ToList();
        }
    }
}
