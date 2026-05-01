using BuildingBlocks.Shared.Core;

namespace Domain.ValueObjects
{
    public sealed class RoleLevel : ValueObject
    {
        public int Value { get; }

        public RoleLevel(int value)
        {
            if (value < 1)
                throw new DomainException("Role level must be greater than 0", ErrorCodes.InvalidInput);

            Value = value;
        }

        public static RoleLevel Create(int value) => new(value);

        private static bool NullCheck(RoleLevel other)
        {
            if (other is null)
                throw new DomainException("The Role Level Can not to be null", ErrorCodes.InvalidInput);

            return true;
        }


        // 🔥 Operator Overloading
        public static bool operator >(RoleLevel left, RoleLevel right)
        {
            NullCheck(left);
            NullCheck(right);

            return left.Value > right.Value;
        }

        public static bool operator <(RoleLevel left, RoleLevel right)
        {
            NullCheck(left);
            NullCheck(right);

            return left.Value < right.Value;
        }

        public static bool operator >=(RoleLevel left, RoleLevel right)
        {
            NullCheck(left);
            NullCheck(right);

            return left.Value >= right.Value;
        }

        public static bool operator <=(RoleLevel left, RoleLevel right)
        {
            NullCheck(left);
            NullCheck(right);

            return left.Value <= right.Value;
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}