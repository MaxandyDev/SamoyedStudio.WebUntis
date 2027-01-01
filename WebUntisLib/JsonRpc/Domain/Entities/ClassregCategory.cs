namespace WebUntis.JsonRpc.Domain.Entities
{
    /// <summary>Category (reason) of a class register event.</summary>
    public sealed class ClassregCategory
    {
        /// <summary>Id that <see cref="ClassregEvent.CategoryId"/> refers to.</summary>
        public int Id { get; }

        /// <summary>Short name.</summary>
        public string Name { get; }

        /// <summary>Long name.</summary>
        public string LongName { get; }

        /// <summary>Id of the <see cref="ClassregCategoryGroup"/>, or null if the category belongs to no group.</summary>
        public int? GroupId { get; }

        /// <summary>Creates an instance with the given values, e.g. for tests.</summary>
        public ClassregCategory(int id, string name, string longName, int? groupId)
        {
            Id = id;
            Name = name;
            LongName = longName;
            GroupId = groupId;
        }
    }
}
