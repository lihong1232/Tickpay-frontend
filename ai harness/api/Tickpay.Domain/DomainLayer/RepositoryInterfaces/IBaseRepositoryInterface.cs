using System.Linq.Expressions;

namespace Tickpay.Domain.RepositoryInterfaces
{
    public interface IBaseRepositoryInterface<T> where T : class, new()
    {
        Task<List<T>> Get(Expression<Func<T, bool>> expression);
        Task<T> Insert(T t);
        Task<bool> Update(T t);
        Task<bool> Delete(T t);
        public void BeginTran();
        public void CommitTran();
        public void RollbackTran();
    }
}
