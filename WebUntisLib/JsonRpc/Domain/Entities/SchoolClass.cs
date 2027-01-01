namespace WebUntis.JsonRpc.Domain.Entities
{
    /// <summary>School class (Klasse).</summary>
    public sealed class SchoolClass
    {
        /// <summary>Internal WebUntis id.</summary>
        public int Id { get; }

        /// <summary>Short name, e.g. "1A".</summary>
        public string Name { get; }

        /// <summary>Long name.</summary>
        public string LongName { get; }

        /// <summary>Foreground color as RRGGBB, or null if none is set.</summary>
        public string ForeColor { get; }

        /// <summary>Background color as RRGGBB, or null if none is set.</summary>
        public string BackColor { get; }

        /// <summary>Id of the <see cref="Department"/>, or null if none is assigned.</summary>
        public int? DepartmentId { get; }

        /// <summary>Id of the first class teacher, or null.</summary>
        public int? TeacherOneId { get; }

        /// <summary>Id of the second class teacher, or null.</summary>
        public int? TeacherTwoId { get; }

        /// <summary>Creates an instance with the given values, e.g. for tests.</summary>
        public SchoolClass(int id, string name, string longName, string foreColor, string backColor,
            int? departmentId, int? teacherOneId, int? teacherTwoId)
        {
            Id = id;
            Name = name;
            LongName = longName;
            ForeColor = foreColor;
            BackColor = backColor;
            DepartmentId = departmentId;
            TeacherOneId = teacherOneId;
            TeacherTwoId = teacherTwoId;
        }
    }
}
