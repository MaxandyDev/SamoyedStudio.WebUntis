using WebUntis.JsonRpc.Domain.Enums;
using WebUntis.Tests.JsonRpc.Support;

namespace WebUntis.Tests.JsonRpc.Endpoints
{
    public class ClassregEndpointTests : EndpointTestBase
    {
        [Fact]
        public async Task GetClassregEvents_MapsAllFields()
        {
            using var api = await TestApi.WithResultAsync("""
                [{"studentid":"100010","surname":"Oban","forname":"Tom","date":20121018,"subject":"VIESO","reason":"Grund",
                  "text":"eats during lesson","categoryId":12,"eventId":55289,"lessonId":16274,"time":1056,
                  "teachers":{"createUser":{"id":1,"name":"SNAPE","externalKey":"123456"},
                              "updateUser":{"id":2,"externalkey":"986"}}}]
                """);

            var ev = Assert.Single(await api.Client.GetClassregEventsAsync(20121018, 20121019));

            AssertRequest(api, "getClassregEvents", """{"startDate":20121018,"endDate":20121019}""");
            Assert.Equal("100010", ev.StudentId);
            Assert.Equal("Oban", ev.Surname);
            Assert.Equal("Tom", ev.ForeName);
            Assert.Equal(new DateTime(2012, 10, 18), ev.Date);
            Assert.Equal("VIESO", ev.Subject);
            Assert.Equal("Grund", ev.Reason);
            Assert.Equal("eats during lesson", ev.Text);
            Assert.Equal(12, ev.CategoryId);
            Assert.Equal(55289, ev.EventId);
            Assert.Equal(16274, ev.LessonId);
            Assert.Equal(Time(10, 56), ev.Time);
            Assert.Equal(1, ev.Teachers.CreateUser.Id);
            Assert.Equal("SNAPE", ev.Teachers.CreateUser.Name);
            Assert.Equal("123456", ev.Teachers.CreateUser.ExternalKey);
            Assert.Null(ev.Teachers.UpdateUser.Name);
            Assert.Equal("986", ev.Teachers.UpdateUser.ExternalKey);
        }

        [Fact]
        public async Task GetClassregEvents_OptionalFieldsMissing()
        {
            using var api = await TestApi.WithResultAsync("""
                [{"studentid":"1","date":20121018,"eventId":1,"lessonId":2,"time":800},
                 {"studentid":"2","date":20121018,"eventId":3,"lessonId":4,"time":800,"teachers":{}}]
                """);

            var events = await api.Client.GetClassregEventsAsync(20121018, 20121018);

            Assert.Null(events[0].CategoryId);
            Assert.Null(events[0].Teachers);
            Assert.Null(events[1].Teachers.CreateUser);
            Assert.Null(events[1].Teachers.UpdateUser);
        }

        [Theory]
        [InlineData(EElementType.Student, EKeyType.Name, 5, "name")]
        [InlineData(EElementType.Student, EKeyType.ExternalKey, 5, "externalkey")]
        [InlineData(EElementType.Klasse, EKeyType.Id, 1, "id")]
        public async Task GetClassregEventsForElement_SendsElement(EElementType type, EKeyType keyType, int apiType, string apiKeyType)
        {
            using var api = await TestApi.WithResultAsync("""
                [{"studentid":"","surname":"Tobermory","date":20180709,"categoryId":2,"eventId":55289,"lessonId":16274,"time":1056}]
                """);

            var ev = Assert.Single(await api.Client.GetClassregEventsForElementAsync(20170814, 20180729, "Tobermory", type, keyType));

            Assert.Equal("Tobermory", ev.Surname);
            AssertRequest(api, "getClassregEvents", $$$"""
                {"options":{"startDate":20170814,"endDate":20180729,
                 "element":{"id":"Tobermory","type":{{{apiType}}},"keyType":"{{{apiKeyType}}}"} } }
                """);
        }

        [Fact]
        public async Task GetClassregCategories_MapsAllFields()
        {
            using var api = await TestApi.WithResultAsync("""
                [{"id":1,"name":"disturbs","longName":"disturbs long"},{"id":6,"name":"late","longName":"late","groupId":2}]
                """);

            var categories = await api.Client.GetClassregCategoriesAsync();

            AssertRequest(api, "getClassregCategories", "{}");
            Assert.Equal(1, categories[0].Id);
            Assert.Equal("disturbs", categories[0].Name);
            Assert.Equal("disturbs long", categories[0].LongName);
            Assert.Null(categories[0].GroupId);
            Assert.Equal(2, categories[1].GroupId);
        }

        [Fact]
        public async Task GetClassregCategoryGroups_MapsAllFields()
        {
            using var api = await TestApi.WithResultAsync("""[{"id":1,"name":"group1"},{"id":2,"name":"group2"}]""");

            var groups = await api.Client.GetClassregCategoryGroupsAsync();

            AssertRequest(api, "getClassregCategoryGroups", "{}");
            Assert.Equal(new[] { 1, 2 }, groups.Select(g => g.Id));
            Assert.Equal("group1", groups[0].Name);
        }
    }
}
