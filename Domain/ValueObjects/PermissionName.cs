namespace Domain.ValueObjects
{
    public sealed class PermissionName : ValueObject
    {
        public string Value { get; }

        private enum PredefinedPermissions
        {
            // .........
        }

        public PermissionName(string value)
        {
            // Validate that the value is not null, empty, or whitespace
            if (string.IsNullOrWhiteSpace(value))
                throw new DomainException("Permission name cannot be null, empty, or whitespace.");

            // Validate that the value is one of the predefined permissions
            if (!Enum.TryParse<PredefinedPermissions>(value, out _))
                throw new DomainException($@"Invalid permission name. Allowed values are:
                                             {string.Join(", ", Enum.GetNames(typeof(PredefinedPermissions)))}.");

            Value = value;
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}