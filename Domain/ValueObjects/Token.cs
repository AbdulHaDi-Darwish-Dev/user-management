namespace Domain.ValueObjects
{
    public sealed class Token : ValueObject
    {
        public string Value { get; }

        public Token(string value)
        {
            // Validate that the value is not null, empty, or whitespace
            if (string.IsNullOrWhiteSpace(value))
                throw new DomainException("Token cannot be null, empty, or whitespace.");

            Value = value;
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}