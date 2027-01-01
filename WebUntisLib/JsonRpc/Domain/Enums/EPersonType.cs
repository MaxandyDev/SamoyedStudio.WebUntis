using WebUntis.JsonRpc.Domain.Entities;

namespace WebUntis.JsonRpc.Domain.Enums
{
    /// <summary>Person type as returned by the authenticate response and used in getPersonId.</summary>
    public enum EPersonType
    {
        /// <summary>Teacher.</summary>
        Teacher = 2,

        /// <summary>Student.</summary>
        Student = 5
    }
}
