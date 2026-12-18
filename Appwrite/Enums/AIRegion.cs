using System;

namespace Appwrite.Enums
{
    public class AIRegion : IEnum
    {
        public string Value { get; private set; }

        public AIRegion(string value)
        {
            Value = value;
        }

        public static AIRegion Eu => new AIRegion("eu");
        public static AIRegion Us => new AIRegion("us");
        public static AIRegion Uk => new AIRegion("uk");
        public static AIRegion Ca => new AIRegion("ca");
        public static AIRegion Au => new AIRegion("au");
        public static AIRegion Jp => new AIRegion("jp");
        public static AIRegion Sg => new AIRegion("sg");
        public static AIRegion In => new AIRegion("in");
    }
}
