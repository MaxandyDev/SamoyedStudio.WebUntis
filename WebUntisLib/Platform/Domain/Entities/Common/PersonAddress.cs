namespace WebUntis.Platform.Domain.Entities.Common
{
    /// <summary>Address and contact data of a person.</summary>
    public sealed record PersonAddress
    {
        /// <summary>Street, at most 100 characters.</summary>
        public string? Street { get; init; }

        /// <summary>City, at most 100 characters.</summary>
        public string? City { get; init; }

        /// <summary>Postal code, at most 20 characters.</summary>
        public string? PostCode { get; init; }

        /// <summary>Country code with two letters, e.g. "DE".</summary>
        public string? Country { get; init; }

        /// <summary>E-mail address.</summary>
        public string? Email { get; init; }

        /// <summary>Phone number.</summary>
        public string? Phone { get; init; }

        /// <summary>Mobile number.</summary>
        public string? Mobile { get; init; }

        /// <summary>Fax number.</summary>
        public string? Fax { get; init; }

        /// <summary>Returns no personal data, so that it cannot end up in a log file by mistake.</summary>
        /// <returns>Name of the type.</returns>
        public override string ToString() => nameof(PersonAddress);
    }
}
