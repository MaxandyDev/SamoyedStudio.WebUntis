using WebUntis.JsonRpc.Domain.Entities;

namespace WebUntis.JsonRpc.Domain.Enums
{
    /// <summary>Type of a substitution entry as defined by the WebUntis API.</summary>
    public enum ESubstitutionType
    {
        /// <summary>Cancelled lesson.</summary>
        Cancel,

        /// <summary>Substitute teacher.</summary>
        Subst,

        /// <summary>Additional period.</summary>
        Add,

        /// <summary>Lesson moved from another time.</summary>
        Shift,

        /// <summary>Room change.</summary>
        Rmchg,

        /// <summary>Locked period.</summary>
        Rmlk,

        /// <summary>Break supervision.</summary>
        Bs,

        /// <summary>Office hour.</summary>
        Oh,

        /// <summary>Standby.</summary>
        Sb,

        /// <summary>Substitution from another source.</summary>
        Other,

        /// <summary>Free period.</summary>
        Free,

        /// <summary>Exam.</summary>
        Exam,

        /// <summary>Activity.</summary>
        Ac,

        /// <summary>Holiday.</summary>
        Holi,

        /// <summary>Substitution text only.</summary>
        Stxt,

        /// <summary>Type that this library does not know.</summary>
        Unknown
    }
}
