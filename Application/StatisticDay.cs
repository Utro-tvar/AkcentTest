using System;
using System.ComponentModel;

namespace AkcentTest.Application
{
    public class StatisticDay
    {
        [DisplayName("День")]
        public DateTime Day { get; set; }

        [DisplayName("Количество сотрудников")]
        public int Number { get; set; }
    }
}
