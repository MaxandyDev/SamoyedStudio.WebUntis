namespace WebUntis.JsonRpc.Domain.Entities
{
    /// <summary>Department of a school.</summary>
    public sealed class Department
    {
        /// <summary>Internal WebUntis id.</summary>
        public int Id { get; }

        /// <summary>Short name.</summary>
        public string Name { get; }

        /// <summary>Long name.</summary>
        public string LongName { get; }

        /// <summary>Creates an instance with the given values, e.g. for tests.</summary>
        public Department(int id, string name, string longName)
        {
            Id = id;
            Name = name;
            LongName = longName;
        }
    }
}
