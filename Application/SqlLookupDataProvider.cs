using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace AkcentTest.Application
{
    internal class SqlLookupDataProvider : ILookupDataProvider
    {
        private readonly string _connectionString;

        public SqlLookupDataProvider(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<NamedId> GetDeps()
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var deps = conn.Query<NamedId>("dbo.sp_GetDeps", commandType: CommandType.StoredProcedure);
                deps = deps.Prepend(new NamedId { Name = "Все", Id = 0 });
                return deps.ToList();
            }
        }

        public List<NamedId> GetPosts()
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var posts = conn.Query<NamedId>("dbo.sp_GetPosts", commandType: CommandType.StoredProcedure);
                posts = posts.Prepend(new NamedId { Name = "Все", Id = 0 });
                return posts.ToList();
            }
        }

        public List<NamedId> GetStatuses()
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var statuses = conn.Query<NamedId>("dbo.sp_GetStatuses", commandType: CommandType.StoredProcedure);
                statuses = statuses.Prepend(new NamedId { Name = "Все", Id = 0 });
                return statuses.ToList();
            }
        }
    }
}
