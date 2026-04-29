namespace API.Attributes
{
    [AttributeUsage(AttributeTargets.Method)]
    public class SlidingWindowRateLimitAttribute : Attribute
    {
        public int Limit { get; }
        public TimeSpan Window { get; }

        public SlidingWindowRateLimitAttribute(int limit, string window)
        {
            Limit = limit;
            Window = ParseWindow(window);
        }

        private static TimeSpan ParseWindow(string window)
        {
            return window switch
            {
                "1m" => TimeSpan.FromMinutes(1),
                "5m" => TimeSpan.FromMinutes(5),
                "10m" => TimeSpan.FromMinutes(10),
                "1h" => TimeSpan.FromHours(1),
                _ => TimeSpan.FromMinutes(3)
            };
        }
    }
}