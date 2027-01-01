using System;

namespace WebUntis.JsonRpc.Domain.Entities
{
    /// <summary>School year.</summary>
    public sealed class Schoolyear
    {
        /// <summary>Id for <see cref="WebUntis.JsonRpc.IJsonRpcClient.GetSchoolClassesAsync"/>.</summary>
        public int Id { get; }

        /// <summary>Name, e.g. "2025/2026".</summary>
        public string Name { get; }

        /// <summary>First day.</summary>
        public DateTime StartDate { get; }

        /// <summary>Last day (inclusive).</summary>
        public DateTime EndDate { get; }

        /// <summary>Creates an instance with the given values, e.g. for tests.</summary>
        public Schoolyear(int id, string name, DateTime startDate, DateTime endDate)
        {
            Id = id;
            Name = name;
            StartDate = startDate;
            EndDate = endDate;
        }
    }
}
