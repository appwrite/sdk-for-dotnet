using System;

namespace Appwrite.Enums
{
    public class SsoProviderType : IEnum
    {
        public string Value { get; private set; }

        public SsoProviderType(string value)
        {
            Value = value;
        }

        public static SsoProviderType Oidc => new SsoProviderType("oidc");
    }
}
