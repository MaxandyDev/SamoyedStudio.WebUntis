namespace WebUntis.Common.Domain.Enums
{
    /// <summary>Marks an enum whose names Untis writes in lower case, e.g. "legal_guardian" instead of "LEGAL_GUARDIAN".</summary>
    [AttributeUsage(AttributeTargets.Enum)]
    internal sealed class LowerCaseNamesAttribute : Attribute
    {
    }
}
