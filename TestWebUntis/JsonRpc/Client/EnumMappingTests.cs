using WebUntis.JsonRpc.Domain.Enums;
using WebUntis.Tests.JsonRpc.Support;

namespace WebUntis.Tests.JsonRpc.Client
{
    public class EnumMappingTests
    {
        [Theory]
        [InlineData("ls", ELessonType.Lesson)]
        [InlineData("oh", ELessonType.OfficeHour)]
        [InlineData("sb", ELessonType.Standby)]
        [InlineData("bs", ELessonType.BreakSupervision)]
        [InlineData("ex", ELessonType.Examination)]
        [InlineData("unbekannt", ELessonType.Lesson)]
        public async Task LessonType(string value, ELessonType expected)
        {
            using var api = await TestApi.WithResultAsync(
                $$"""[{"id":1,"date":20250101,"startTime":800,"endTime":850,"lstype":"{{value}}"}]""");

            Assert.Equal(expected, Assert.Single(await api.Client.GetTimetableAsync(1, EElementType.Klasse)).LessonType);
        }

        [Theory]
        [InlineData("", EPeriodCode.Regular)]
        [InlineData("cancelled", EPeriodCode.Cancelled)]
        [InlineData("irregular", EPeriodCode.Irregular)]
        public async Task PeriodCode(string value, EPeriodCode expected)
        {
            using var api = await TestApi.WithResultAsync(
                $$"""[{"id":1,"date":20250101,"startTime":800,"endTime":850,"code":"{{value}}"}]""");

            Assert.Equal(expected, Assert.Single(await api.Client.GetTimetableAsync(1, EElementType.Klasse)).Code);
        }

        [Theory]
        [InlineData("cancel", ESubstitutionType.Cancel)]
        [InlineData("subst", ESubstitutionType.Subst)]
        [InlineData("add", ESubstitutionType.Add)]
        [InlineData("shift", ESubstitutionType.Shift)]
        [InlineData("rmchg", ESubstitutionType.Rmchg)]
        [InlineData("rmlk", ESubstitutionType.Rmlk)]
        [InlineData("bs", ESubstitutionType.Bs)]
        [InlineData("oh", ESubstitutionType.Oh)]
        [InlineData("sb", ESubstitutionType.Sb)]
        [InlineData("other", ESubstitutionType.Other)]
        [InlineData("free", ESubstitutionType.Free)]
        [InlineData("exam", ESubstitutionType.Exam)]
        [InlineData("ac", ESubstitutionType.Ac)]
        [InlineData("holi", ESubstitutionType.Holi)]
        [InlineData("stxt", ESubstitutionType.Stxt)]
        [InlineData("neu", ESubstitutionType.Unknown)]
        public async Task SubstitutionType(string value, ESubstitutionType expected)
        {
            using var api = await TestApi.WithResultAsync(
                $$"""[{"type":"{{value}}","lsid":1,"date":20250101,"startTime":800,"endTime":850}]""");

            Assert.Equal(expected, Assert.Single(await api.Client.GetSubstitutionsAsync(20250101, 20250101)).Type);
        }
    }
}
