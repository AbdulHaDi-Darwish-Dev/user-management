namespace Domain.ValueObjects
{
    public sealed class RoleName : ValueObject
    {
        public string Value { get; }

        private enum PredefinedRoles
        {
            SuperAdmin,
            Admin,
            User
        }

        public RoleName(string value)
        {
            // Validate that the value is not null, empty, or whitespace
            if (string.IsNullOrWhiteSpace(value))
                throw new DomainException("Role name cannot be null, empty, or whitespace.");

            // Validate that the value is one of the predefined roles
            if (!Enum.TryParse<PredefinedRoles>(value, out _))
                throw new DomainException($@"Invalid role name. Allowed values are:
                                             {string.Join(", ", Enum.GetNames(typeof(PredefinedRoles)))}.");

            Value = value;
        }

        public bool IsElevated()
        {
            return Value == "Admin" || Value == "SuperAdmin";
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}