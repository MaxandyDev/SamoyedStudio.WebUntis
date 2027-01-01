using System.Runtime.CompilerServices;
using WebUntis.JsonRpc;

namespace WebUntis.Tests.Architecture
{
    /// <summary>
    /// Keeps the structure of the library clean: the APIs are independent of each other and share only
    /// Common, and the domain does not know how data is transferred.
    /// </summary>
    public class ArchitectureTests
    {
        private static readonly string[] Apis = { "JsonRpc", "OneRoster", "Platform" };

        private static readonly Type[] LibraryTypes = typeof(JsonRpcClient).Assembly.GetTypes()
            .Where(t => t.Namespace?.StartsWith("WebUntis.", StringComparison.Ordinal) == true)
            .ToArray();

        private static List<string> Violations(Func<Type, bool> source, Func<Type, bool> forbidden) => LibraryTypes
            .Where(source)
            .SelectMany(type => DependencyScanner.FindDependencies(type).Where(forbidden).Select(d => $"{type.FullName} -> {d.FullName}"))
            .ToList();

        private static bool IsIn(Type type, string area) => (type.Namespace + ".").StartsWith($"WebUntis.{area}.", StringComparison.Ordinal);

        private static bool IsLayer(Type type, string layer) => (type.Namespace + ".").Contains($".{layer}.", StringComparison.Ordinal);

        [Fact]
        public void EveryType_BelongsToCommonOrOneApi()
        {
            Assert.Empty(LibraryTypes
                .Where(t => !t.IsDefined(typeof(CompilerGeneratedAttribute), false))
                .Where(t => !IsIn(t, "Common") && !Apis.Any(api => IsIn(t, api)))
                .Select(t => t.FullName));
        }

        [Theory]
        [InlineData("JsonRpc")]
        [InlineData("OneRoster")]
        [InlineData("Platform")]
        public void Apis_DoNotKnowEachOther(string api)
        {
            Assert.Empty(Violations(t => IsIn(t, api), d => Apis.Any(other => other != api && IsIn(d, other))));
        }

        [Fact]
        public void Common_DoesNotKnowAnyApi()
        {
            Assert.Empty(Violations(t => IsIn(t, "Common"), d => Apis.Any(api => IsIn(d, api))));
        }

        [Fact]
        public void Domain_DoesNotKnowOtherLayers()
        {
            Assert.Empty(Violations(t => IsLayer(t, "Domain"), d => IsLayer(d, "Application") || IsLayer(d, "Infrastructure")));
        }

        [Fact]
        public void Scanner_FindsDependenciesInsideMethods()
        {
            // Otherwise the tests above could succeed without checking anything.
            Type stateMachine = typeof(JsonRpcClient).GetNestedTypes(System.Reflection.BindingFlags.NonPublic)
                .First(t => t.Name.Contains("GetTeachersAsync"));

            Assert.Contains("WebUntis.JsonRpc.Infrastructure.Protocol.Dtos.TeacherDto",
                DependencyScanner.FindDependencies(stateMachine).Select(d => d.FullName));
        }
    }
}
