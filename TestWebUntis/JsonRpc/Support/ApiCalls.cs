using WebUntis.JsonRpc.Application.Commands;
using WebUntis.JsonRpc.Domain.Enums;
using WebUntis.JsonRpc;

namespace WebUntis.Tests.JsonRpc.Support
{
    /// <summary>
    /// All methods that require a session. Tests that apply to every method use this list.
    /// Add new API methods here (enforced by ApiCallsTests).
    /// </summary>
    public static class ApiCalls
    {
        private static readonly Dictionary<string, Func<JsonRpcClient, CancellationToken, Task<object>>> Calls = new()
        {
            ["LogoutSessionAsync"] = async (c, ct) => await c.LogoutSessionAsync(ct),
            ["GetTeachersAsync"] = async (c, ct) => await c.GetTeachersAsync(ct),
            ["GetStudentsAsync"] = async (c, ct) => await c.GetStudentsAsync(ct),
            ["GetSchoolClassesAsync"] = async (c, ct) => await c.GetSchoolClassesAsync(ct),
            ["GetSubjectsAsync"] = async (c, ct) => await c.GetSubjectsAsync(ct),
            ["GetRoomsAsync"] = async (c, ct) => await c.GetRoomsAsync(ct),
            ["GetDepartmentsAsync"] = async (c, ct) => await c.GetDepartmentsAsync(ct),
            ["GetHolidaysAsync"] = async (c, ct) => await c.GetHolidaysAsync(ct),
            ["GetTimegridAsync"] = async (c, ct) => await c.GetTimegridAsync(ct),
            ["GetStatusDataAsync"] = async (c, ct) => await c.GetStatusDataAsync(ct),
            ["GetCurrentSchoolyearAsync"] = async (c, ct) => await c.GetCurrentSchoolyearAsync(ct),
            ["GetSchoolyearsAsync"] = async (c, ct) => await c.GetSchoolyearsAsync(ct),
            ["GetTimetableAsync"] = async (c, ct) => await c.GetTimetableAsync(71, EElementType.Klasse, ct: ct),
            ["GetTimetableCustomizableAsync"] = async (c, ct) => await c.GetTimetableCustomizableAsync(
                new GetTimetableCustomizableCommand.TimetableCustomizableOptions
                {
                    Element = new GetTimetableCustomizableCommand.TimetableElement(71, EElementType.Klasse)
                }, ct),
            ["GetTimetableWithAbsencesAsync"] = async (c, ct) => await c.GetTimetableWithAbsencesAsync(20150105, 20150111, ct: ct),
            ["GetSubstitutionsAsync"] = async (c, ct) => await c.GetSubstitutionsAsync(20111107, 20111116, ct: ct),
            ["GetExamsAsync"] = async (c, ct) => await c.GetExamsAsync(1, 20140101, 20141231, ct),
            ["GetExamTypesAsync"] = async (c, ct) => await c.GetExamTypesAsync(ct),
            ["GetClassregEventsAsync"] = async (c, ct) => await c.GetClassregEventsAsync(20121018, 20121018, ct),
            ["GetClassregEventsForElementAsync"] = async (c, ct) => await c.GetClassregEventsForElementAsync(
                20170814, 20180729, 42, EElementType.Student, ct: ct),
            ["GetClassregCategoriesAsync"] = async (c, ct) => await c.GetClassregCategoriesAsync(ct),
            ["GetClassregCategoryGroupsAsync"] = async (c, ct) => await c.GetClassregCategoryGroupsAsync(ct),
            ["GetPersonIdAsync"] = async (c, ct) => await c.GetPersonIdAsync(EPersonType.Student, "Talisker", "James", ct: ct),
            ["GetLatestImportTimeAsync"] = async (c, ct) => await c.GetLatestImportTimeAsync(ct),
            ["GetLatestImportDateTimeAsync"] = async (c, ct) => await c.GetLatestImportDateTimeAsync(ct),
        };

        public static IEnumerable<object[]> All => Calls.Keys.Select(name => new object[] { name });

        /// <summary>All methods that return a result (all except logout).</summary>
        public static IEnumerable<object[]> WithResult
            => Calls.Keys.Where(name => name != "LogoutSessionAsync").Select(name => new object[] { name });

        public static IReadOnlyCollection<string> Names => Calls.Keys;

        public static Task<object> InvokeAsync(string name, JsonRpcClient client, CancellationToken ct = default)
            => Calls[name](client, ct);

        /// <summary>Return value if an error is logged instead of thrown.</summary>
        public static object DefaultResult(string name) => name switch
        {
            "LogoutSessionAsync" => false,
            "GetPersonIdAsync" => 0,
            "GetLatestImportTimeAsync" => 0L,
            "GetLatestImportDateTimeAsync" => default(DateTime),
            _ => null
        };
    }
}
