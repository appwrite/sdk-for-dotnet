using System;

namespace Appwrite.Enums
{
    public class SsoDomainStatus : IEnum
    {
        public string Value { get; private set; }

        public SsoDomainStatus(string value)
        {
            Value = value;
        }

        public static SsoDomainStatus Unverified => new SsoDomainStatus("unverified");
        public static SsoDomainStatus Verified => new SsoDomainStatus("verified");
    }
}
