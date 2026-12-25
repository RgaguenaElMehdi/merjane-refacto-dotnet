using Refacto.DotNet.Controllers.Application;

namespace Refacto.DotNet.Controllers.Infrastructure
{
    public class SystemClock : IClock
    {
        public DateTime Now => DateTime.Now;
    }
}
