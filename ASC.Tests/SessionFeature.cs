using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;

namespace ASC.Tests
{
    public class SessionFeature : ISessionFeature
    {
        public ISession Session { get; set; } = default!;
    }
}
