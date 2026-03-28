using System.Text.RegularExpressions;

namespace Domain.ValueObjects
{
    public sealed class Username : ValueObject
    {
        private static readonly Regex UsernameRegex =
           new(@"^[a-zA-Z0-9_]{3,25}$", RegexOptions.Compiled);

        public string Value { get; }

        public Username(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new DomainException("The Username Can't to be Null or Empty!");

            if (value.Length < 3 || value.Length > 25)
                throw new DomainException("Username must be between 3 and 25 characters");

            if (!UsernameRegex.IsMatch(value))
                throw new ArgumentException("Username can only contain letters, numbers, and underscore.");

            Value = value;
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}