using System.Net;
using System.Net.Sockets;
using System.Text;
using Newtonsoft.Json.Linq;
using WebUntis.Application.Client;

namespace WebUntis.Tests.Client
{
    /// <summary>Tests the client with its default configuration against a real local HTTP server.</summary>
    public class DefaultTransportTests
    {
        [Fact]
        public async Task SessionCookie_IsSentOnce_EvenIfServerSetsItsOwn()
        {
            using var listener = StartListener(out string url);
            var cookies = new List<string>();
            Task server = Task.Run(async () =>
            {
                for (int i = 0; i < 3; i++)
                {
                    HttpListenerContext context = await listener.GetContextAsync();
                    cookies.Add(context.Request.Headers["Cookie"]);

                    using var reader = new StreamReader(context.Request.InputStream);
                    JObject request = JObject.Parse(await reader.ReadToEndAsync());
                    string result = (string)request["method"] == "authenticate"
                        ? "{\"sessionId\":\"ABC\",\"personType\":2,\"personId\":17}"
                        : "[]";

                    context.Response.AddHeader("Set-Cookie", "JSESSIONID=SERVER; Path=/");
                    byte[] body = Encoding.UTF8.GetBytes("{\"id\":\"" + request["id"] + "\",\"result\":" + result + "}");
                    await context.Response.OutputStream.WriteAsync(body);
                    context.Response.Close();
                }
            });

            using var client = new WebUntisClient(url, "schule");
            await client.StartSessionAsync("u", "p", "c");
            await client.GetTeachersAsync();
            await client.StartSessionAsync("u", "p", "c");
            await server;

            Assert.Equal(new[] { null, "JSESSIONID=ABC", null }, cookies);
        }

        private static HttpListener StartListener(out string url)
        {
            var probe = new TcpListener(IPAddress.Loopback, 0);
            probe.Start();
            int port = ((IPEndPoint)probe.LocalEndpoint).Port;
            probe.Stop();

            url = $"http://localhost:{port}";
            var listener = new HttpListener();
            listener.Prefixes.Add(url + "/");
            listener.Start();
            return listener;
        }
    }
}
