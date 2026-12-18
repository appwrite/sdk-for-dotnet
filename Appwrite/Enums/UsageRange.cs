using System;

namespace Appwrite.Enums
{
    public class UsageRange : IEnum
    {
        public string Value { get; private set; }

        public UsageRange(string value)
        {
            Value = value;
        }

        public static UsageRange TwentyFourHours => new UsageRange("24h");
        public static UsageRange ThirtyDays => new UsageRange("30d");
        public static UsageRange NinetyDays => new UsageRange("90d");
    }
}
