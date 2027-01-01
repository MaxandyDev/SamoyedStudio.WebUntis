namespace WebUntis.OneRoster.Domain.Enums
{
    /// <summary>Kind of an organization. WebUntis only uses <see cref="School"/>.</summary>
    public enum EOrganizationType
    {
        /// <summary>The server sent no value or one that this library does not know.</summary>
        Unknown,

        /// <summary>School.</summary>
        School,

        /// <summary>Department of a school.</summary>
        Department,

        /// <summary>Local organization.</summary>
        Local,

        /// <summary>School district.</summary>
        District,

        /// <summary>State.</summary>
        State,

        /// <summary>National organization.</summary>
        National
    }
}
