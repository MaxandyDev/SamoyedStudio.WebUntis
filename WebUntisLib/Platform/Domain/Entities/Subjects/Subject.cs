using WebUntis.Platform.Domain.Entities.Common;

namespace WebUntis.Platform.Domain.Entities.Subjects
{
    /// <summary>Subject.</summary>
    public sealed class Subject
    {
        /// <summary>Internal WebUntis id.</summary>
        public long Id { get; init; }

        /// <summary>External id, or null.</summary>
        public string? ExternKey { get; init; }

        /// <summary>Time of the last change. Times without a time zone are treated as UTC.</summary>
        public DateTimeOffset? DateLastModified { get; init; }

        /// <summary>Unique short name.</summary>
        public string ShortName { get; init; } = "";

        /// <summary>Long name.</summary>
        public string? LongName { get; init; }

        /// <summary>Alternate name.</summary>
        public string? AlternateName { get; init; }

        /// <summary>Shows whether the subject is active.</summary>
        public bool Active { get; init; }

        /// <summary>Free text.</summary>
        public string? Text { get; init; }

        /// <summary>Shows whether absences are checked in this subject.</summary>
        public bool AbsenceCheck { get; init; }

        /// <summary>Shows whether the teaching content has to be entered.</summary>
        public bool TeachingContentIsCompulsory { get; init; }

        /// <summary>Codes from Untis.</summary>
        public string? Codes { get; init; }

        /// <summary>Kind of subject, or null.</summary>
        public MasterDataReference? SubjectType { get; init; }

        /// <summary>Assigned teaching qualifications.</summary>
        public IReadOnlyList<MasterDataReference> TeachingQualifications { get; init; } = Array.Empty<MasterDataReference>();

        /// <summary>Assigned departments.</summary>
        public IReadOnlyList<MasterDataReference> Departments { get; init; } = Array.Empty<MasterDataReference>();

        /// <summary>Assigned subject groups.</summary>
        public IReadOnlyList<MasterDataReference> SubjectGroups { get; init; } = Array.Empty<MasterDataReference>();
    }
}
