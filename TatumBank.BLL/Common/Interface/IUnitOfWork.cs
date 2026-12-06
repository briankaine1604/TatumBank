namespace TatumBank.BLL.Common.Interface;

public interface IUnitOfWork
{
    void Begin();
    void Commit();
    void Rollback();
}