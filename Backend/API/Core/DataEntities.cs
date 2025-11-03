using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Data.Entity.Core.EntityClient;
using System.Data.SqlClient;
using System.Linq;

namespace Core
{
    public partial class DataEntities : DbContext
    {
        public static Dictionary<string, int> ServerLoads = new Dictionary<string, int>
        {
            { @"52.206.202.113,2222", 0 },
            // Danh sách server cân bằng tải chống DDOS
        };
        public static List<UserTransactions> TempUserTransaction = new List<UserTransactions>();
        public static Dictionary<string, decimal?> TempUserCommission = new Dictionary<string, decimal?>();
        public static Dictionary<string, decimal?> TempUserCommissionMaxout = new Dictionary<string, decimal?>();
        public static void SetUserCommission(string userId, decimal? amount)
        {
            if (TempUserCommission.ContainsKey(userId))
            {
                TempUserCommission[userId] += amount;
            }
            else
            {
                TempUserCommission.Add(userId, amount);
            }
        }
        public static decimal GetUserCommission(string userId)
        {
            TempUserCommission.TryGetValue(userId, out decimal? value);
            return value ?? 0;
        }
        public static void SetUserCommissionMaxout(string userId, decimal? amount, string userName = null, string code = null, string commission = null)
        {
            if (TempUserCommissionMaxout.ContainsKey(userId))
            {
                TempUserCommissionMaxout[userId] += amount;
            }
            else
            {
                TempUserCommissionMaxout.Add(userId, amount);
            }
        }
        public static decimal GetUserCommissionMaxout(string userId)
        {
            TempUserCommissionMaxout.TryGetValue(userId, out decimal? value);
            return value ?? 0;
        }
        public DataEntities(string connectionString, bool write = true, bool lazyLoading = true)
        {
            Database.Connection.ConnectionString = connectionString;
            if (!write)
                Configuration.LazyLoadingEnabled = write;
            if (!lazyLoading)
            {
                Configuration.ProxyCreationEnabled = lazyLoading;
                Configuration.AutoDetectChangesEnabled = lazyLoading;
            }
        }
        public static string ConnectionString(string host, int? databaseName, string server = null)
        {
            var entityCnxStringBuilder = new EntityConnectionStringBuilder(System.Configuration.ConfigurationManager.ConnectionStrings["DataEntities"].ConnectionString);
            SqlConnectionStringBuilder sqlBuilder = null;
            if (host.Contains("localhost"))
            {
                sqlBuilder = new SqlConnectionStringBuilder(entityCnxStringBuilder.ProviderConnectionString)
                {
                    DataSource = @"52.206.202.113,2222",
                    InitialCatalog = Enum_Database.Label[(int)databaseName],
                    IntegratedSecurity = false,
                    UserID = "sa",
                    Password = C_Config.PassDb
                };
            }
            else if (host == "repl")
            {
                // Db ReadOnly
                // Server chạy Replication (Cân bằng tải) thay ở đây
                if (server == null)
                {
                    server = ServerLoads.OrderBy(s => s.Value).First().Key;
                    ServerLoads[server]++;
                }

                Random random = new Random();
                sqlBuilder = new SqlConnectionStringBuilder(entityCnxStringBuilder.ProviderConnectionString)
                {
                    DataSource = server,
                    InitialCatalog = Enum_Database.Label[(int)databaseName],
                    IntegratedSecurity = false,
                    MaxPoolSize = 1000,
                    Pooling = true,
                    UserID = "sa",
                    Password = C_Config.PassDb
                };
            }
            else
            {
                // Db Read | Write
                // Server chạy Production thay ở đây
                sqlBuilder = new SqlConnectionStringBuilder(entityCnxStringBuilder.ProviderConnectionString)
                {
                    DataSource = @"52.206.202.113,2222",
                    InitialCatalog = Enum_Database.Label[(int)databaseName],
                    IntegratedSecurity = false,
                    MaxPoolSize = 1000,
                    Pooling = true,
                    UserID = "sa",
                    Password = C_Config.PassDb
                };
            }

            return sqlBuilder?.ConnectionString;
        }
        public static DataEntities Create(string host, int? databaseName, bool write = true, bool lazyLoading = true)
        {
            return new DataEntities(ConnectionString(host, databaseName), write, lazyLoading);
        }
        public bool Exists<T>(T entity) where T : class
        {
            var check = Set<T>().Local.IndexOf(entity) > -1;
            return check;
        }
        public ObservableCollection<T> Get<T>() where T : class
        {
            var check = Set<T>().Local;
            return check;
        }
    }
}
