namespace WebUntis.JsonRpc.Domain.Entities
{
    /// <summary>Student of a school.</summary>
    public sealed class Student
    {
        /// <summary>Internal WebUntis id.</summary>
        public int Id { get; }

        /// <summary>External key.</summary>
        public string Key { get; }

        /// <summary>Short name.</summary>
        public string Name { get; }

        /// <summary>First name.</summary>
        public string ForeName { get; }

        /// <summary>Surname.</summary>
        public string LongName { get; }

        /// <summary>"male" or "female", or null if unknown.</summary>
        public string Gender { get; }

        /// <summary>Creates an instance with the given values, e.g. for tests.</summary>
        public Student(int id, string key, string name, string foreName, string longName, string gender)
        {
            Id = id;
            Key = key;
            Name = name;
            ForeName = foreName;
            LongName = longName;
            Gender = gender;
        }
    }
}
