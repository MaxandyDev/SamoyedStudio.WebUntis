using System;

namespace WebUntis.JsonRpc.Domain.Entities
{
    /// <summary>Holiday or vacation period.</summary>
    public sealed class Holiday
    {
        /// <summary>Internal WebUntis id.</summary>
        public int Id { get; }

        /// <summary>Short name.</summary>
        public string Name { get; }

        /// <summary>Long name.</summary>
        public string LongName { get; }

        /// <summary>First day.</summary>
        public DateTime StartDate { get; }

        /// <summary>Last day (inclusive).</summary>
        public DateTime EndDate { get; }

        /// <summary>Creates an instance with the given values, e.g. for tests.</summary>
        public Holiday(int id, string name, string longName, DateTime startDate, DateTime endDate)
        {
            Id = id;
            Name = name;
            LongName = longName;
            StartDate = startDate;
            EndDate = endDate;
        }
    }
}
