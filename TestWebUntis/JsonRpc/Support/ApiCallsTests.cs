using WebUntis.JsonRpc;

namespace WebUntis.Tests.JsonRpc.Support
{
    public class ApiCallsTests
    {
        [Fact]
        public void AllAsyncClientMethods_AreListed()
        {
            var clientMethods = typeof(JsonRpcClient).GetMethods()
                .Where(m => m.DeclaringType == typeof(JsonRpcClient)
                            && typeof(Task).IsAssignableFrom(m.ReturnType)
                            && m.Name != "StartSessionAsync")
                .Select(m => m.Name)
                .OrderBy(n => n, StringComparer.Ordinal);

            Assert.Equal(clientMethods, ApiCalls.Names.OrderBy(n => n, StringComparer.Ordinal));
        }
    }
}
