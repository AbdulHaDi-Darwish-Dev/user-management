using NUlid;

namespace Domain.ValueObjects
{
    public sealed class ID : ValueObject
    {
        public string Value { get; }

        private ID() { }

        private ID(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) throw new DomainException("ID cannot be empty");

            Value = value;
        }

        public static ID New()
        {
            return new ID(Ulid.NewUlid().ToString());
        }

        public static ID From(string value)
        {
            if (!Ulid.TryParse(value, out _))
                throw new DomainException("Invalid ULID format for ID");

            return new ID(value);
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }

        public override string ToString() => Value.ToString();
    }
}