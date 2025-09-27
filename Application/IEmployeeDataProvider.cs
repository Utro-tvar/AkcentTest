using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AkcentTest.Application
{
    public interface IEmployeeDataProvider
    {
        Task<List<EmployeeData>> GetEmployeesAsync(int status = 0, int dep = 0, int post = 0, string searchString = "");
        Task<List<StatisticDay>> GetStatisticsAsync(DateTime start, DateTime end, int status, bool employed);
    }
}
