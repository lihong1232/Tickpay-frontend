using Domain.Infrastructure;
using SqlSugar;
using System.Linq.Expressions;
using Tickpay.Infrastructure.DomainLayer.Model;
using Tickpay.Infrastructure.InfrastructureLayer;

namespace TickpayInfrastructure
{
    public class BaseRepository<T> : IBaseRepositoryInterface<T> where T : class, new()
    {
        public async Task<T> Insert(T t)
        {
            var result = ConnectionManager.WriteDb.Insertable(t);
            return await result.ExecuteReturnEntityAsync().ConfigureAwait(false);
        }

        public async Task<bool> Delete(T t, Expressionable<T> e = null)
        {
            IDeleteable<T> result = null;
            if (e != null)
            {
                result = ConnectionManager.WriteDb.Deleteable<T>().Where(e.ToExpression());
                return await result.ExecuteCommandAsync().ConfigureAwait(false) > 0;
            }

            result = ConnectionManager.WriteDb.Deleteable(t);
            return await result.ExecuteCommandAsync().ConfigureAwait(false) > 0;
        }

        public async Task<bool> Update(T t, Expressionable<T> e = null)
        {
            IUpdateable<T> result = null;
            if (e != null)
            {
                result = ConnectionManager.WriteDb.Updateable<T>(t).Where(e.ToExpression());
                return await result.ExecuteCommandAsync().ConfigureAwait(false) > 0;
            }
            result = ConnectionManager.WriteDb.Updateable(t);
            return await result.ExecuteCommandAsync().ConfigureAwait(false) > 0;
        }

        public async Task<List<T>> Get(Expression<Func<T, bool>> expression)
        {
            return await ConnectionManager.ReadDb.Queryable<T>()
            .Where(expression).ToListAsync()
               .ConfigureAwait(false);
        }

        public async Task<PageObject<T>> GetPageList(int pageIndex, int pageSize,
         Expression<Func<T, bool>> expression, Expression<Func<T, object>> orderExpression)
        {
            PageObject<T> result = new PageObject<T>();

            RefAsync<int> totalCount = 0;
            var roleList = await ConnectionManager.ReadDb.Queryable<T>().Where(expression)
.OrderByDescending(orderExpression).ToPageListAsync(pageIndex, pageSize, totalCount);

            result.TotalCount = totalCount.Value;
            result.Items = roleList;
            return result;
        }

        public SqlSugarTransaction BeginTran()
        {
            return ConnectionManager.WriteDb.UseTran();
        }
        public void CommitTran(SqlSugarTransaction tran)
        {
            tran.CommitTran();
        }
        public void RollbackTran(SqlSugarTransaction tran)
        {
            tran.RollbackTran();
        }
    }
}
