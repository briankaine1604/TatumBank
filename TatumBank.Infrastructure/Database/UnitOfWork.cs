using System.Data;
using TatumBank.BLL.Common.Interface;

namespace TatumBank.Infrastructure.Database
{
    public class UnitOfWork : IUnitOfWork, IDisposable, IDbSession
    {
        public IDbConnection Connection { get; }
        public IDbTransaction? Transaction { get; private set; }

        public UnitOfWork(IDbConnectionFactory factory)
        {
            Connection = factory.CreateConnection();
            Connection.Open();
        }

        public void Begin()
        {
            if (Transaction != null)
                throw new InvalidOperationException("A transaction is already in progress.");

            Transaction = Connection.BeginTransaction();
        }

        public void Commit()
        {
            if (Transaction == null)
                throw new InvalidOperationException("No transaction in progress.");

            Transaction.Commit();
            Transaction.Dispose();
            Transaction = null;
        }

        public void Rollback()
        {
            if (Transaction == null) return;

            Transaction.Rollback();
            Transaction.Dispose();
            Transaction = null;
        }

        public void Dispose()
        {
            Rollback();
            Connection.Dispose();
        }
    }
}