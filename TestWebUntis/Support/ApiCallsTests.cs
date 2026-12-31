using WebUntis.Application.Client;

namespace WebUntis.Tests.Support
{
    public class ApiCallsTests
    {
        [Fact]
        public void AllAsyncClientMethods_AreListed()
        {
            var clientMethods = typeof(WebUntisClient).GetMethods()
                .Where(m => m.DeclaringType == typeof(WebUntisClient)
                            && typeof(Task).IsAssignableFrom(m.ReturnType)
                            && m.Name != "StartSessionAsync")
                .Select(m => m.Name)
                .OrderBy(n => n, StringComparer.Ordinal);

            Assert.Equal(clientMethods, ApiCalls.Names.OrderBy(n => n, StringComparer.Ordinal));
        }
    }
}
