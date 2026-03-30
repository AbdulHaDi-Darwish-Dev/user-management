namespace Domain.ValueObjects
{
    public sealed class PasswordHash : ValueObject
    {
        public string Value { get; }

        public PasswordHash(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length < 8)
                throw new DomainException("Password hash cannot be empty and Password must be at least 8 characters long.");

            Value = value;
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}