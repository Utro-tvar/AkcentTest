using AkcentTest.Application;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AkcentTest.Mocks
{
    internal class MockEmployeeDataProvider : IEmployeeDataProvider
    {
        public Task<List<EmployeeData>> GetEmployeesAsync(string sortBy = "", int status = 0, int dep = 0, int post = 0, string searchString = "")
        {
            var employees = new List<EmployeeData>
            {
                new EmployeeData
                {
                    Name = "Иван Иванов",
                    Status = "Активен",
                    Department = "ИТ-отдел",
                    Post = "Разработчик",
                    DateEmploy = new DateTime(2020, 5, 10),
                    DateUnemploy = DateTime.MinValue
                },
                new EmployeeData
                {
                    Name = "Петр Петров",
                    Status = "Уволен",
                    Department = "Бухгалтерия",
                    Post = "Бухгалтер",
                    DateEmploy = new DateTime(2018, 2, 1),
                    DateUnemploy = new DateTime(2022, 3, 15)
                },
                new EmployeeData
                {
                    Name = "Светлана Сидорова",
                    Status = "В отпуске",
                    Department = "Отдел кадров",
                    Post = "Менеджер",
                    DateEmploy = new DateTime(2019, 9, 20),
                    DateUnemploy = DateTime.MinValue
                }
            };

            return Task.FromResult(employees);
        }

        public Task<List<StatisticDay>> GetStatistics(DateTime start, DateTime end, int status, bool employed)
        {
            var statistics = new List<StatisticDay>();

            var rnd = new Random();
            for (var day = start; day <= end; day = day.AddDays(1))
            {
                statistics.Add(new StatisticDay
                {
                    Day = day,
                    EmployeeNum = rnd.Next(5, 20)
                });
            }

            return Task.FromResult(statistics);
        }
    }
}
