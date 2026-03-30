namespace Domain.ValueObjects
{
    public sealed class PermissionName : ValueObject
    {
        public string Value { get; }

        public PermissionName(string value)
        {
            // Validate that the value is not null, empty, or whitespace
            if (string.IsNullOrWhiteSpace(value))
                throw new DomainException("Permission name cannot be null, empty, or whitespace.");

            Value = value;
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}