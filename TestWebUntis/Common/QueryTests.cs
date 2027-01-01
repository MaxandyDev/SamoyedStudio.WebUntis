using WebUntis.Common.Application.Queries;
using WebUntis.Common.Domain.Enums;

namespace WebUntis.Tests.Common
{
    public class QueryTests
    {
        [Theory]
        [InlineData(EFilterOperator.Equal, "a='b'")]
        [InlineData(EFilterOperator.NotEqual, "a!='b'")]
        [InlineData(EFilterOperator.Greater, "a>'b'")]
        [InlineData(EFilterOperator.GreaterOrEqual, "a>='b'")]
        [InlineData(EFilterOperator.Less, "a<'b'")]
        [InlineData(EFilterOperator.LessOrEqual, "a<='b'")]
        [InlineData(EFilterOperator.Contains, "a~'b'")]
        public void Filter_Operators(EFilterOperator comparison, string expected)
        {
            Assert.Equal(expected, ApiFilter.Where("a", comparison, "b").ToString());
        }

        [Fact]
        public void Filter_CombinesTwoConditions()
        {
            ApiFilter one = ApiFilter.Where("role", EFilterOperator.Equal, "student");

            Assert.Equal("role='student' AND name~'x'", one.And("name", EFilterOperator.Contains, "x").ToString());
            Assert.Equal("role='student' OR role='teacher'", one.Or("role", EFilterOperator.Equal, "teacher").ToString());
            Assert.Throws<InvalidOperationException>(
                () => one.And("a", EFilterOperator.Equal, "b").Or("c", EFilterOperator.Equal, "d"));
        }

        [Fact]
        public void Filter_ChangedAfter_UsesUtc()
        {
            Assert.Equal("dateLastModified>'2025-12-31T23:00:00Z'",
                ApiFilter.ChangedAfter(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.FromHours(1))).ToString());
        }

        [Fact]
        public void Filter_Raw_IsUnchanged()
        {
            ApiFilter filter = ApiFilter.Raw("schoolyearId=1");

            Assert.Equal("schoolyearId=1", filter.ToString());
            Assert.Throws<InvalidOperationException>(() => filter.And("a", EFilterOperator.Equal, "b"));
        }

        [Fact]
        public void Filter_InvalidValues_Throw()
        {
            Assert.Throws<ArgumentException>(() => ApiFilter.Where("a", EFilterOperator.Equal, "O'Neill"));
            Assert.Throws<ArgumentException>(() => ApiFilter.Where(" ", EFilterOperator.Equal, "b"));
            Assert.Throws<ArgumentNullException>(() => ApiFilter.Where("a", EFilterOperator.Equal, null));
            Assert.Throws<ArgumentException>(() => ApiFilter.Raw(""));
            Assert.Throws<ArgumentOutOfRangeException>(() => ApiFilter.Where("a", (EFilterOperator)99, "b"));
        }

        [Fact]
        public void Query_Parameters()
        {
            Assert.Equal("limit=100&offset=0", Text(new ListQuery()));
            Assert.Equal("limit=50&offset=10&sort=name&orderBy=desc&filter=x=1", Text(new ListQuery
            {
                Limit = 50, Offset = 10, SortBy = "name", Descending = true, Filter = ApiFilter.Raw("x=1")
            }));
            Assert.Equal("limit=100&offset=0&sort=name&orderBy=asc", Text(new ListQuery { SortBy = "name" }));
            Assert.Throws<ArgumentOutOfRangeException>(() => Text(new ListQuery { Limit = 0 }));
            Assert.Throws<ArgumentOutOfRangeException>(() => Text(new ListQuery { Offset = -1 }));
        }

        [Theory]
        [InlineData(0, new[] { 0 })]
        [InlineData(2, new[] { 0 })]
        [InlineData(3, new[] { 0, 3 })]
        [InlineData(7, new[] { 0, 3, 6 })]
        public async Task PageReader_LoadsAllPages(int total, int[] offsets)
        {
            var requested = new List<int>();

            List<int> all = await PageReader.ReadAllAsync(new ListQuery { Limit = 3 }, i => i.ToString(), query =>
            {
                requested.Add(query.Offset);
                return Task.FromResult(Enumerable.Range(0, total).Skip(query.Offset).Take(query.Limit).ToList());
            });

            Assert.Equal(Enumerable.Range(0, total), all);
            Assert.Equal(offsets, requested);
        }

        [Fact]
        public async Task PageReader_ServerIgnoresLimit_StopsAfterFirstPage()
        {
            int calls = 0;

            List<int> all = await PageReader.ReadAllAsync(new ListQuery { Limit = 2 }, i => i.ToString(), _ =>
            {
                calls++;
                return Task.FromResult(new List<int> { 1, 2, 3 });
            });

            Assert.Equal(3, all.Count);
            Assert.Equal(1, calls);
        }

        [Fact]
        public async Task PageReader_ServerIgnoresOffset_DoesNotLoopForever()
        {
            await Assert.ThrowsAsync<InvalidOperationException>(() => PageReader.ReadAllAsync(new ListQuery { Limit = 2 },
                i => i.ToString(), _ => Task.FromResult(new List<int> { 1, 2 })));
        }

        private static string Text(ListQuery query) => string.Join("&", query.ToParameters().Select(p => $"{p.Key}={p.Value}"));
    }
}
