using StackExchange.Redis;

namespace Utility
{
    public class RedisHelper
    {
        private ConnectionMultiplexer redis { get; set; }
        private IDatabase db { get; set; }

        public static RedisHelper singleInstance = null;
        public RedisHelper(string connection)
        {
            redis = ConnectionMultiplexer.Connect(connection);
            db = redis.GetDatabase();
            singleInstance = this;
        }

        /// <summary>
        /// 增加缓存
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="second"></param>
        /// <returns></returns>
        public bool SetValue(string key, object value, int second = 300)
        {
            TimeSpan ts = DateTime.Now.AddSeconds(second).Subtract(DateTime.Now);
            return db.StringSet(key, Newtonsoft.Json.JsonConvert.SerializeObject(value), ts);
        }

        /// <summary>
        /// 查询缓存
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public string GetValue(string key)
        {
            return db.StringGet(key);
        }

        /// <summary>
        /// 删除缓存
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public bool DeleteKey(string key)
        {
            return db.KeyDelete(key);
        }

        /// <summary>
        /// 判断缓存是否存在
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public bool ExistKey(string key)
        {
            return db.KeyExists(key);
        }
    }
}
