using AkcentTest.Application;
using System.Collections.Generic;

namespace AkcentTest.Mocks
{
    internal class MockLookupDataProvider : ILookupDataProvider
    {
        public List<NamedId> GetDeps()
        {
            return new List<NamedId>
            {
                new NamedId { Id = 0, Name = "None" },
                new NamedId { Id = 1, Name = "Бухгалтерия" },
                new NamedId { Id = 2, Name = "Отдел кадров" },
                new NamedId { Id = 3, Name = "ИТ-отдел" },
            };
        }

        public List<NamedId> GetPosts()
        {
            return new List<NamedId>
            {
                new NamedId { Id = 0, Name = "None" },
                new NamedId { Id = 1, Name = "Директор" },
                new NamedId { Id = 2, Name = "Менеджер" },
                new NamedId { Id = 3, Name = "Разработчик" },
                new NamedId { Id = 4, Name = "Тестировщик" },
            };
        }

        public List<NamedId> GetStatuses()
        {
            return new List<NamedId>
            {
                new NamedId { Id = 0, Name = "None" },
                new NamedId { Id = 1, Name = "Активен" },
                new NamedId { Id = 2, Name = "Уволен" },
                new NamedId { Id = 3, Name = "В отпуске" },
            };
        }
    }
}
