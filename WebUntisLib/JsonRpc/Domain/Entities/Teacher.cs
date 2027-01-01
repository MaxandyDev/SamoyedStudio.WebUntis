namespace WebUntis.JsonRpc.Domain.Entities
{
    /// <summary>Teacher of a school.</summary>
    public sealed class Teacher
    {
        /// <summary>Internal WebUntis id.</summary>
        public int Id { get; }

        /// <summary>Short name.</summary>
        public string Name { get; }

        /// <summary>First name.</summary>
        public string ForeName { get; }

        /// <summary>Surname.</summary>
        public string LongName { get; }

        /// <summary>Foreground color as RRGGBB, or null if none is set.</summary>
        public string ForeColor { get; }

        /// <summary>Background color as RRGGBB, or null if none is set.</summary>
        public string BackColor { get; }

        /// <summary>Creates an instance with the given values, e.g. for tests.</summary>
        public Teacher(int id, string name, string foreName, string longName, string foreColor, string backColor)
        {
            Id = id;
            Name = name;
            ForeName = foreName;
            LongName = longName;
            ForeColor = foreColor;
            BackColor = backColor;
        }
    }
}
