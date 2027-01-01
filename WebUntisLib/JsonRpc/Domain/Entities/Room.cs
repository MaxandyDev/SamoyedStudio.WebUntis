namespace WebUntis.JsonRpc.Domain.Entities
{
    /// <summary>Room of a school.</summary>
    public sealed class Room
    {
        /// <summary>Internal WebUntis id.</summary>
        public int Id { get; }

        /// <summary>Short name.</summary>
        public string Name { get; }

        /// <summary>Long name.</summary>
        public string LongName { get; }

        /// <summary>Foreground color as RRGGBB, or null if none is set.</summary>
        public string ForeColor { get; }

        /// <summary>Background color as RRGGBB, or null if none is set.</summary>
        public string BackColor { get; }

        /// <summary>Creates an instance with the given values, e.g. for tests.</summary>
        public Room(int id, string name, string longName, string foreColor, string backColor)
        {
            Id = id;
            Name = name;
            LongName = longName;
            ForeColor = foreColor;
            BackColor = backColor;
        }
    }
}
