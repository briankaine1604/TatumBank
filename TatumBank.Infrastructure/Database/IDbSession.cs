using System.Data;

namespace TatumBank.Infrastructure.Database
{
    public interface IDbSession
    {
        IDbConnection Connection { get; }
        IDbTransaction? Transaction { get; }
    }
}