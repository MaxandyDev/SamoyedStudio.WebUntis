namespace WebUntis.JsonRpc.Domain.Entities
{
    /// <summary>Group of class register categories.</summary>
    public sealed class ClassregCategoryGroup
    {
        /// <summary>Id that <see cref="ClassregCategory.GroupId"/> refers to.</summary>
        public int Id { get; }

        /// <summary>Name of the group.</summary>
        public string Name { get; }

        /// <summary>Creates an instance with the given values, e.g. for tests.</summary>
        public ClassregCategoryGroup(int id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}
