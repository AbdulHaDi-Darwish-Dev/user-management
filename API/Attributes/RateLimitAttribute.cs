namespace API.Attributes
{
    [AttributeUsage(AttributeTargets.Method)]
    public class RateLimitAttribute : Attribute
    {
        public int Limit { get; }
        public TimeSpan Window { get; }

        public RateLimitAttribute(int limit, string window)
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
                "1h" => TimeSpan.FromHours(1),
                _ => TimeSpan.FromMinutes(1)
            };
        }
    }
}