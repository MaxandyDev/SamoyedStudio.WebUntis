using WebUntis.Platform.Domain.Entities.Timetables;
using WebUntis.Platform.Domain.Enums;
using WebUntis.Tests.Platform.Support;

namespace WebUntis.Tests.Platform
{
    public class TimetableTests
    {
        private static async Task<Timetable> LoadAsync(string response)
        {
            using var api = new PlatformFixture(response);
            return await api.Client.Timetable.GetPeriodsAsync(new long[] { 1 });
        }

        [Fact]
        public async Task MasterData_ReturnsCurrentElementsOfPeriod()
        {
            Timetable timetable = await LoadAsync(PlatformCalls.Find("timetable").Response);
            Period period = Assert.Single(timetable.Periods);

            Assert.Equal("d8", Assert.Single(timetable.MasterData.GetTeachers(period)).DisplayName);
            Assert.Equal("d1", Assert.Single(timetable.MasterData.GetClasses(period)).DisplayName);
            Assert.Equal("d2", Assert.Single(timetable.MasterData.GetDepartments(period)).DisplayName);
            Assert.Equal("d3", Assert.Single(timetable.MasterData.GetRooms(period)).DisplayName);
            Assert.Equal("d4", Assert.Single(timetable.MasterData.GetStudentGroups(period)).DisplayName);
            Assert.Equal("d5", Assert.Single(timetable.MasterData.GetStudents(period)).DisplayName);
            Assert.Equal("#FF0000", Assert.Single(timetable.MasterData.GetSubjects(period)).Color);
            Assert.Equal(EPeriodType.NormalTeachingPeriod, period.Type);
            Assert.Equal(new DateTime(2025, 9, 1, 7, 55, 0), period.Start);
            Assert.False(period.IsCancelled);

            TimeGridSlot slot = timetable.TimetableData.TimeGrids[0].TimeGridSlots[0];
            Assert.Equal(new TimeSpan(7, 55, 0), slot.StartTime);
            Assert.Equal(new TimeSpan(8, 40, 0), slot.EndTime);
        }

        [Fact]
        public async Task IncompleteResponses_ResultInEmptyValues()
        {
            Assert.Empty((await LoadAsync("{}")).Periods);

            Timetable timetable = await LoadAsync("""{"masterData":null,"timetableData":{"periods":[{"id":1,"start":"2025-09-01T08:00:00","end":"2025-09-01T09:00:00","status":"CANCELLED","type":"NEW_TYPE","rooms":null,"teachers":[{"id":5,"status":"REGULAR"}]}]}}""");
            Period period = Assert.Single(timetable.Periods);

            Assert.True(period.IsCancelled);
            Assert.Equal(EPeriodType.Unknown, period.Type);
            Assert.Null(period.Exam);
            Assert.Empty(timetable.MasterData.GetRooms(period));
            Assert.Empty(timetable.MasterData.GetTeachers(period));
        }
    }
}
