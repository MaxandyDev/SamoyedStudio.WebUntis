namespace WebUntis.Common.Domain.Enums
{
    /// <summary>Comparison in an <see cref="Application.Queries.ApiFilter"/>.</summary>
    public enum EFilterOperator
    {
        /// <summary>Equal to the value.</summary>
        Equal,

        /// <summary>Not equal to the value.</summary>
        NotEqual,

        /// <summary>Greater than the value.</summary>
        Greater,

        /// <summary>Greater than or equal to the value.</summary>
        GreaterOrEqual,

        /// <summary>Less than the value.</summary>
        Less,

        /// <summary>Less than or equal to the value.</summary>
        LessOrEqual,

        /// <summary>Contains the value.</summary>
        Contains
    }
}
