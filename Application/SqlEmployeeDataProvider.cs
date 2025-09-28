using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace AkcentTest.Application
{
    internal class SqlEmployeeDataProvider : IEmployeeDataProvider
    {
        private readonly SqlConnection _connection;

        public SqlEmployeeDataProvider(SqlConnection connection)
        {
            _connection = connection;
        }

        public async Task<List<EmployeeData>> GetEmployeesAsync(int status = 0, int dep = 0, int post = 0, string searchString = "")
        {
            var employees = await _connection.QueryAsync<EmployeeData>(
                "dbo.sp_GetPersons",
                new
                {
                    StatusId = status,
                    DepId = dep,
                    PostId = post,
                    LastNamePart = searchString,
                },
                commandType: CommandType.StoredProcedure
                );

            return employees.ToList();
        }

        public async Task<List<StatisticDay>> GetStatisticsAsync(DateTime start, DateTime end, int status, bool employed)
        {
            var stats = await _connection.QueryAsync<StatisticDay>(
                "dbo.sp_GetStats",
                new
                {
                    StartDate = start,
                    EndDate = end,
                    StatusId = status,
                    Employed = employed
                },
                commandType: CommandType.StoredProcedure
                );

            return stats.ToList();
        }
    }
}
