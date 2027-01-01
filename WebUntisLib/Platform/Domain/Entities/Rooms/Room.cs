using WebUntis.Platform.Domain.Entities.Common;

namespace WebUntis.Platform.Domain.Entities.Rooms
{
    /// <summary>Room.</summary>
    public sealed class Room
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

        /// <summary>Shows whether the room is active.</summary>
        public bool Active { get; init; }

        /// <summary>Free text.</summary>
        public string? Text { get; init; }

        /// <summary>Number of places.</summary>
        public int? Capacity { get; init; }

        /// <summary>Number of places for exams.</summary>
        public int? CapacityForExams { get; init; }

        /// <summary>Area in square meters.</summary>
        public int? Area { get; init; }

        /// <summary>Number of seconds that a booking has to be made in advance.</summary>
        public int? BookNoLaterThan { get; init; }

        /// <summary>Shows whether the room can be booked.</summary>
        public bool BookingPossible { get; init; }

        /// <summary>Shows whether the room is only available for reservations.</summary>
        public bool ReservationsOnly { get; init; }

        /// <summary>Shows whether the room is an area that requires supervision.</summary>
        public bool SupervisionArea { get; init; }

        /// <summary>Person in charge, or null.</summary>
        public RoomManager? PersonInChargeUser { get; init; }

        /// <summary>Building, or null. It has no external id.</summary>
        public MasterDataReference? Building { get; init; }

        /// <summary>Department, or null.</summary>
        public MasterDataReference? Department { get; init; }

        /// <summary>Kind of room, or null.</summary>
        public MasterDataReference? RoomType { get; init; }

        /// <summary>Assigned resources, e.g. a projector.</summary>
        public IReadOnlyList<MasterDataReference> Resources { get; init; } = Array.Empty<MasterDataReference>();

        /// <summary>Assigned room groups.</summary>
        public IReadOnlyList<MasterDataReference> RoomGroups { get; init; } = Array.Empty<MasterDataReference>();
    }
}
