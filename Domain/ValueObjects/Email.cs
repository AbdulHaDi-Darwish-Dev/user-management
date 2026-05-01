using BuildingBlocks.Shared.Core;
using System.Text.RegularExpressions;

namespace Domain.ValueObjects
{
    public sealed class Email : ValueObject
    {
        public string Value { get; }

        public Email(string value)
        {
            // Validate that the value is not null, empty, or whitespace
            if (string.IsNullOrWhiteSpace(value))
                throw new DomainException("Email cannot be null, empty, or whitespace.", ErrorCodes.InvalidInput);

            value = value.Trim();

            if (!IsValidEmail(value))
                throw new DomainException("Email format is invalid.", ErrorCodes.InvalidInput);

            Value = value;
        }

        private bool IsValidEmail(string email)
        {
            var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");

            return regex.IsMatch(email);
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}