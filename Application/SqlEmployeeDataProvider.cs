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
        private readonly string _connectionString;

        public SqlEmployeeDataProvider(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<List<EmployeeData>> GetEmployeesAsync(int status = 0, int dep = 0, int post = 0, string searchString = "")
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var employees = await conn.QueryAsync<EmployeeData>(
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
        }

        public async Task<List<StatisticDay>> GetStatisticsAsync(DateTime start, DateTime end, int status, bool employed)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                var stats = await conn.QueryAsync<StatisticDay>(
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
}
