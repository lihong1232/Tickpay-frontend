using SqlSugar;
using Utility;

namespace Domain.Infrastructure
{
    public class ConnectionManager
    {
        private static string ReadConnection()
        {
            return Appsettings.Configuration.GetSection("db:MssqlConnectionString").Value;
        }

        private static string WriteConnection()
        {
            return Appsettings.Configuration.GetSection("db:MssqlConnectionString").Value;
        }

        public static SqlSugarScope ReadDb = new SqlSugarScope(new ConnectionConfig()
        {
            DbType = DbType.MySql,
            ConnectionString = ReadConnection(),
            IsAutoCloseConnection = true,
            LanguageType = LanguageType.English,
        },
         db =>
         {
             //单例参数配置，所有上下文生效
             db.Aop.OnLogExecuting = (sql, p) =>
             {
                 Console.WriteLine(sql);
             };
         });

        public static SqlSugarScope WriteDb = new SqlSugarScope(new ConnectionConfig()
        {
            DbType = DbType.MySql,
            ConnectionString = WriteConnection(),
            IsAutoCloseConnection = true,
            LanguageType = LanguageType.English,
        },
        db =>
        {
            //单例参数配置，所有上下文生效
            db.Aop.OnLogExecuting = (sql, p) =>
            {
                Console.WriteLine(sql);
            };
        });
    }
}
