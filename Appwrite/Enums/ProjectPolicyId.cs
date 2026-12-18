using System;

namespace Appwrite.Enums
{
    public class ProjectPolicyId : IEnum
    {
        public string Value { get; private set; }

        public ProjectPolicyId(string value)
        {
            Value = value;
        }

        public static ProjectPolicyId PasswordDictionary => new ProjectPolicyId("password-dictionary");
        public static ProjectPolicyId PasswordHistory => new ProjectPolicyId("password-history");
        public static ProjectPolicyId PasswordStrength => new ProjectPolicyId("password-strength");
        public static ProjectPolicyId PasswordPersonalData => new ProjectPolicyId("password-personal-data");
        public static ProjectPolicyId PasswordPwned => new ProjectPolicyId("password-pwned");
        public static ProjectPolicyId PasswordRotation => new ProjectPolicyId("password-rotation");
        public static ProjectPolicyId SessionAlert => new ProjectPolicyId("session-alert");
        public static ProjectPolicyId SessionDuration => new ProjectPolicyId("session-duration");
        public static ProjectPolicyId SessionInvalidation => new ProjectPolicyId("session-invalidation");
        public static ProjectPolicyId SessionLimit => new ProjectPolicyId("session-limit");
        public static ProjectPolicyId UserLimit => new ProjectPolicyId("user-limit");
        public static ProjectPolicyId MembershipPrivacy => new ProjectPolicyId("membership-privacy");
        public static ProjectPolicyId MfaFactors => new ProjectPolicyId("mfa-factors");
        public static ProjectPolicyId DenyAliasedEmail => new ProjectPolicyId("deny-aliased-email");
        public static ProjectPolicyId DenyDisposableEmail => new ProjectPolicyId("deny-disposable-email");
        public static ProjectPolicyId DenyFreeEmail => new ProjectPolicyId("deny-free-email");
        public static ProjectPolicyId DenyCorporateEmail => new ProjectPolicyId("deny-corporate-email");
        public static ProjectPolicyId DenyRealtimeGuests => new ProjectPolicyId("deny-realtime-guests");
        public static ProjectPolicyId Passkey => new ProjectPolicyId("passkey");
        public static ProjectPolicyId AccountDevices => new ProjectPolicyId("account-devices");
        public static ProjectPolicyId AiData => new ProjectPolicyId("ai-data");
    }
}
