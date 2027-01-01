namespace WebUntis.JsonRpc.Domain.Entities
{
    /// <summary>
    /// Reference to a klasse, teacher, subject or room of a period. Contains the fields that were
    /// requested with KlasseFields, TeacherFields, SubjectFields or RoomFields; all others are null.
    /// </summary>
    public sealed class PeriodElementRef
    {
        /// <summary>Internal id, or null if "id" was not requested.</summary>
        public int? Id { get; }

        /// <summary>Short name, or null if "name" was not requested.</summary>
        public string Name { get; }

        /// <summary>Long name, or null if "longname" was not requested.</summary>
        public string LongName { get; }

        /// <summary>External key, or null if "externalkey" was not requested.</summary>
        public string ExternalKey { get; }

        /// <summary>Creates an instance with the given values, e.g. for tests.</summary>
        public PeriodElementRef(int? id, string name, string longName, string externalKey)
        {
            Id = id;
            Name = name;
            LongName = longName;
            ExternalKey = externalKey;
        }
    }
}
