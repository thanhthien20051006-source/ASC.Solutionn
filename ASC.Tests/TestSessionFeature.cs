using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;

namespace ASC.Tests
{
    internal sealed class TestSessionFeature : ISessionFeature
    {
        public ISession Session { get; set; } = default!;
    }
}
