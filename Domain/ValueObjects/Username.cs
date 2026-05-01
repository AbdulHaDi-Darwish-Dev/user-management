using BuildingBlocks.Shared.Core;
using System.Text.RegularExpressions;

namespace Domain.ValueObjects
{
    public sealed class Username : ValueObject
    {
        private static readonly Regex UsernameRegex =
            new(@"^(?=(?:.*[a-zA-Z]){4,})[a-zA-Z0-9_]{4,25}$", RegexOptions.Compiled);

        public string Value { get; }

        public Username(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new DomainException("The Username Can't to be Null or Empty!", ErrorCodes.InvalidInput);

            if (value.Length < 4 || value.Length > 25)
                throw new DomainException("Username must be between 4 and 25 characters", ErrorCodes.InvalidInput);

            if (!UsernameRegex.IsMatch(value))
                throw new DomainException("Username can only contain letters, numbers, and underscore , and must to contain letters.", ErrorCodes.InvalidInput);

            Value = value;
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}