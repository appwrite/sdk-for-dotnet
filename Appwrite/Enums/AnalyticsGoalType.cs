using System;

namespace Appwrite.Enums
{
    public class AnalyticsGoalType : IEnum
    {
        public string Value { get; private set; }

        public AnalyticsGoalType(string value)
        {
            Value = value;
        }

        public static AnalyticsGoalType Event => new AnalyticsGoalType("event");
        public static AnalyticsGoalType Page => new AnalyticsGoalType("page");
    }
}
