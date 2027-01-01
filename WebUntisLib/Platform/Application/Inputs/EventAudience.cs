using WebUntis.Platform.Domain.Enums;

namespace WebUntis.Platform.Application.Inputs
{
    /// <summary>
    /// People who see an event. A whole group has to be chosen explicitly with <see cref="All"/>, because an empty list of
    /// ids would otherwise make an event visible to everybody by mistake.
    /// </summary>
    public sealed class EventAudience
    {
        /// <summary>Group.</summary>
        public EEventAudience Group { get; }

        /// <summary>Selected members of the group. Empty for the whole group.</summary>
        public IReadOnlyList<long> Ids { get; }

        private EventAudience(EEventAudience group, IReadOnlyList<long> ids)
        {
            Group = group;
            Ids = ids;
        }

        /// <summary>Everybody in the group sees the event.</summary>
        /// <param name="group">Group. Departments are not possible here.</param>
        /// <returns>The audience.</returns>
        /// <exception cref="ArgumentException">The group requires ids.</exception>
        public static EventAudience All(EEventAudience group)
        {
            CheckGroup(group);
            if (group == EEventAudience.Department)
                throw new ArgumentException("Events for departments require ids.", nameof(group));

            return new EventAudience(group, Array.Empty<long>());
        }

        /// <summary>Only certain members of the group see the event.</summary>
        /// <param name="group">Group. The whole school is not possible here.</param>
        /// <param name="ids">
        /// At least one internal id: ids of the master data, e.g. of teachers, or for administrators, directorate, staff and
        /// other users the ids of the users.
        /// </param>
        /// <returns>The audience.</returns>
        /// <exception cref="ArgumentException">There are no ids, or the group does not permit any.</exception>
        public static EventAudience Only(EEventAudience group, IEnumerable<long> ids)
        {
            CheckGroup(group);
            ArgumentNullException.ThrowIfNull(ids);

            if (group == EEventAudience.School)
                throw new ArgumentException("Events for the whole school cannot have ids.", nameof(group));

            long[] list = ids.Distinct().ToArray();
            if (list.Length == 0)
                throw new ArgumentException("At least one id is required. Use All for the whole group.", nameof(ids));

            return new EventAudience(group, list);
        }

        private static void CheckGroup(EEventAudience group)
        {
            if (group == EEventAudience.Unknown || !Enum.IsDefined(group))
                throw new ArgumentException("A valid group is required.", nameof(group));
        }
    }
}
