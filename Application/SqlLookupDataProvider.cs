using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace AkcentTest.Application
{
    internal class SqlLookupDataProvider : ILookupDataProvider
    {
        private readonly SqlConnection _connection;

        public SqlLookupDataProvider(SqlConnection connection)
        {
            _connection = connection;
        }

        public List<NamedId> GetDeps()
        {
            var deps = _connection.Query<NamedId>("dbo.sp_GetDeps", commandType: CommandType.StoredProcedure);
            deps = deps.Prepend(new NamedId { Name = "Все", Id = 0 });
            return deps.ToList();
        }

        public List<NamedId> GetPosts()
        {
            var posts = _connection.Query<NamedId>("dbo.sp_GetPosts", commandType: CommandType.StoredProcedure);
            posts = posts.Prepend(new NamedId { Name = "Все", Id = 0 });
            return posts.ToList();
        }

        public List<NamedId> GetStatuses()
        {
            var statuses = _connection.Query<NamedId>("dbo.sp_GetStatuses", commandType: CommandType.StoredProcedure);
            statuses = statuses.Prepend(new NamedId { Name = "Все", Id = 0 });
            return statuses.ToList();
        }
    }
}
