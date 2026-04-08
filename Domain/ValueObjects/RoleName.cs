namespace Domain.ValueObjects
{
    public sealed class RoleName : ValueObject
    {
        public string Value { get; }

        public RoleName(string value)
        {
            // Validate that the value is not null, empty, or whitespace
            if (string.IsNullOrWhiteSpace(value))
                throw new DomainException("Role name cannot be null, empty, or whitespace.");

            Value = value;
        }
        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}