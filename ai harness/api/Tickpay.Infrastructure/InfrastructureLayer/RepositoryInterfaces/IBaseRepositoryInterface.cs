using SqlSugar;
using System.Linq.Expressions;
using Tickpay.Infrastructure.DomainLayer.Model;

namespace Tickpay.Infrastructure.InfrastructureLayer
{
    public interface IBaseRepositoryInterface<T> where T : class, new()
    {
        Task<T> Insert(T t);
        Task<bool> Delete(T t, Expressionable<T> e = null);
        Task<bool> Update(T t, Expressionable<T> e = null);
        Task<List<T>> Get(Expression<Func<T, bool>> expression);

        Task<PageObject<T>> GetPageList(int pageIndex, int pageSize,
      Expression<Func<T, bool>> expression, Expression<System.Func<T, object>> orderExpression);

        public SqlSugarTransaction BeginTran();
        public void CommitTran(SqlSugarTransaction tran);
        public void RollbackTran(SqlSugarTransaction tran);
    }
}
