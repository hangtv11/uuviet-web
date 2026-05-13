using Microsoft.AspNetCore.Hosting.Server;

using StackExchange.Redis;

using UuViet.Models;

namespace UuViet
{
    public interface IRedisService
    {
        Task SaveData(string key, string value);

        Task SaveData(string key, string value, TimeSpan timeExpired);

        Task<string> ReadData(string key);

        Task ClearCache(string key);

        List<RedisKey> GetKeys(string key = "");
        Task ClearMatchKey(string keys);
    }
    public class RedisService : IRedisService
    {
        private string env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? string.Empty;
        private static readonly RedisSetting redisSetting;
        static RedisService()
        {
            var builder = new ConfigurationBuilder()
                 .SetBasePath(Directory.GetCurrentDirectory())
                 .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
                 .AddJsonFile("appsettings.Production.json", optional: true, reloadOnChange: false)
                 .AddEnvironmentVariables();

            IConfigurationRoot configuration = builder.Build();
            redisSetting = configuration.GetSection(nameof(RedisSetting)).Get<RedisSetting>();

            ConfigurationOptions config = new ConfigurationOptions
            {
                ServiceName = redisSetting.ServiceName,
                Password = redisSetting.Password,
                AbortOnConnectFail = false,
                ConnectTimeout = 3000,
            };
            foreach (var item in redisSetting.TcpServer)
            {
                config.EndPoints.Add(item, redisSetting.Port);
            }
            if (lazyConnection == null)
                lazyConnection = new Lazy<ConnectionMultiplexer>(() =>
                {
                    return ConnectionMultiplexer.Connect(config);
                });
        }

        private static Lazy<ConnectionMultiplexer> lazyConnection;

        private static ConnectionMultiplexer Connection
        {
            get
            {
                return lazyConnection.Value;
            }
        }

        public async Task SaveData(string key, string value)
        {
            key = $"{key}_{env}";
            var cache = Connection.GetDatabase();
            await cache.StringSetAsync(key, value);
        }

        public async Task SaveData(string key, string value, TimeSpan timeExpired)
        {
            key = $"{key}_{env}";
            var cache = Connection.GetDatabase();
            await cache.StringSetAsync(key, value, timeExpired);
        }

        public async Task<string> ReadData(string key)
        {
            key = $"{key}_{env}";
            var cache = Connection.GetDatabase();
            var _data = await cache.StringGetAsync(key);
            return _data.ToString();
        }

        public async Task ClearCache(string key)
        {
            key = $"{key}_{env}";
            var cache = Connection.GetDatabase();
            //await cache.KeyDeleteAsync(key);
            var deleted = await cache.KeyDeleteAsync(key);
        }

        public List<RedisKey> GetKeys(string key = "")
        {
            // Wrapper cho async version để maintain backward compatibility
            return GetKeysAsync(key).GetAwaiter().GetResult();
        }

        public async Task ClearMatchKey(string key)
        {
            await ClearMatchKeyWithKey(key);
        }

        public async Task<List<RedisKey>> GetKeysAsync(string key = "")
        {
            var pattern = string.IsNullOrEmpty(key) ? "*" : $"*{key}*";
            var result = new List<RedisKey>();

            var tasks = redisSetting.TcpServer.Select(async endpoint =>
            {
                var keys = new List<RedisKey>();
                try
                {
                    var connection = await GetConnectionAsync(endpoint, redisSetting.Port, redisSetting.ServiceName, redisSetting.Password).ConfigureAwait(false);
                    var server = connection.GetServer($"{endpoint}:{redisSetting.Port}");

                    if (server != null && server.IsConnected)
                    {
                        // Replace KeysAsync with synchronous Keys method and use Task.Run to make it async
                        var serverKeys = await Task.Run(() => server.Keys(pattern: pattern).ToList()).ConfigureAwait(false);
                        keys.AddRange(serverKeys);
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Lỗi khi lấy key từ {endpoint}: {ex.Message}", ex);
                }

                return keys;
            });

            var results = await Task.WhenAll(tasks).ConfigureAwait(false);
            foreach (var keyList in results)
            {
                result.AddRange(keyList);
            }

            return result;
        }

        private async Task<ConnectionMultiplexer> GetConnectionAsync(string host, int port, string serviceName, string password)
        {
            var config = new ConfigurationOptions
            {
                EndPoints = { $"{host}:{port}" },
                ServiceName = serviceName,
                Password = password,
                AbortOnConnectFail = false,
                ConnectTimeout = 3000,
            };

            return await ConnectionMultiplexer.ConnectAsync(config);
        }
        public async Task ClearMatchKeyWithKey(string key = "")
        {
            var pattern = string.IsNullOrEmpty(key) ? "*" : $"*{key}*";

            var tasks = redisSetting.TcpServer.Select(async endpoint =>
            {
                int count = 0;
                try
                {
                    var connection = await GetConnectionAsync(endpoint, redisSetting.Port, redisSetting.ServiceName, redisSetting.Password).ConfigureAwait(false);
                    var server = connection.GetServer($"{endpoint}:{redisSetting.Port}");
                    var db = connection.GetDatabase();

                    if (server != null && server.IsConnected)
                    {
                        var serverKeys = await Task.Run(() => server.Keys(pattern: pattern).ToList()).ConfigureAwait(false);
                        foreach (var key in serverKeys) {
                            if (await db.KeyDeleteAsync(key).ConfigureAwait(false))
                            {
                                count++;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Ghi log nếu cần
                    throw new Exception($"Lỗi khi xóa key từ {endpoint}: {ex.Message}", ex);
                }

                return count;
            });

            var results = await Task.WhenAll(tasks).ConfigureAwait(false);

        }

    }
}
