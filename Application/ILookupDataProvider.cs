using System.Collections.Generic;

namespace AkcentTest.Application
{
    public interface ILookupDataProvider
    {
        List<NamedId> GetStatuses();
        List<NamedId> GetDeps();
        List<NamedId> GetPosts();
    }
}
