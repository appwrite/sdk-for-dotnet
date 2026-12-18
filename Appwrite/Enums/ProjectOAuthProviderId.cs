using System;

namespace Appwrite.Enums
{
    public class ProjectOAuthProviderId : IEnum
    {
        public string Value { get; private set; }

        public ProjectOAuthProviderId(string value)
        {
            Value = value;
        }

        public static ProjectOAuthProviderId Amazon => new ProjectOAuthProviderId("amazon");
        public static ProjectOAuthProviderId Apple => new ProjectOAuthProviderId("apple");
        public static ProjectOAuthProviderId Appwrite => new ProjectOAuthProviderId("appwrite");
        public static ProjectOAuthProviderId Atlassian => new ProjectOAuthProviderId("atlassian");
        public static ProjectOAuthProviderId Auth0 => new ProjectOAuthProviderId("auth0");
        public static ProjectOAuthProviderId Authentik => new ProjectOAuthProviderId("authentik");
        public static ProjectOAuthProviderId Autodesk => new ProjectOAuthProviderId("autodesk");
        public static ProjectOAuthProviderId Bird => new ProjectOAuthProviderId("bird");
        public static ProjectOAuthProviderId Bitbucket => new ProjectOAuthProviderId("bitbucket");
        public static ProjectOAuthProviderId Bitly => new ProjectOAuthProviderId("bitly");
        public static ProjectOAuthProviderId Box => new ProjectOAuthProviderId("box");
        public static ProjectOAuthProviderId Clerk => new ProjectOAuthProviderId("clerk");
        public static ProjectOAuthProviderId Cloudflare => new ProjectOAuthProviderId("cloudflare");
        public static ProjectOAuthProviderId Dailymotion => new ProjectOAuthProviderId("dailymotion");
        public static ProjectOAuthProviderId Discord => new ProjectOAuthProviderId("discord");
        public static ProjectOAuthProviderId Disqus => new ProjectOAuthProviderId("disqus");
        public static ProjectOAuthProviderId Dropbox => new ProjectOAuthProviderId("dropbox");
        public static ProjectOAuthProviderId Etsy => new ProjectOAuthProviderId("etsy");
        public static ProjectOAuthProviderId Facebook => new ProjectOAuthProviderId("facebook");
        public static ProjectOAuthProviderId Figma => new ProjectOAuthProviderId("figma");
        public static ProjectOAuthProviderId Fusionauth => new ProjectOAuthProviderId("fusionauth");
        public static ProjectOAuthProviderId Github => new ProjectOAuthProviderId("github");
        public static ProjectOAuthProviderId Gitlab => new ProjectOAuthProviderId("gitlab");
        public static ProjectOAuthProviderId Google => new ProjectOAuthProviderId("google");
        public static ProjectOAuthProviderId Huggingface => new ProjectOAuthProviderId("huggingface");
        public static ProjectOAuthProviderId Instagram => new ProjectOAuthProviderId("instagram");
        public static ProjectOAuthProviderId Kakao => new ProjectOAuthProviderId("kakao");
        public static ProjectOAuthProviderId Keycloak => new ProjectOAuthProviderId("keycloak");
        public static ProjectOAuthProviderId Kick => new ProjectOAuthProviderId("kick");
        public static ProjectOAuthProviderId Line => new ProjectOAuthProviderId("line");
        public static ProjectOAuthProviderId Linear => new ProjectOAuthProviderId("linear");
        public static ProjectOAuthProviderId Linkedin => new ProjectOAuthProviderId("linkedin");
        public static ProjectOAuthProviderId Microsoft => new ProjectOAuthProviderId("microsoft");
        public static ProjectOAuthProviderId Naver => new ProjectOAuthProviderId("naver");
        public static ProjectOAuthProviderId Netlify => new ProjectOAuthProviderId("netlify");
        public static ProjectOAuthProviderId Notion => new ProjectOAuthProviderId("notion");
        public static ProjectOAuthProviderId Oidc => new ProjectOAuthProviderId("oidc");
        public static ProjectOAuthProviderId Okta => new ProjectOAuthProviderId("okta");
        public static ProjectOAuthProviderId Patreon => new ProjectOAuthProviderId("patreon");
        public static ProjectOAuthProviderId Paypal => new ProjectOAuthProviderId("paypal");
        public static ProjectOAuthProviderId PaypalSandbox => new ProjectOAuthProviderId("paypalSandbox");
        public static ProjectOAuthProviderId Podio => new ProjectOAuthProviderId("podio");
        public static ProjectOAuthProviderId Railway => new ProjectOAuthProviderId("railway");
        public static ProjectOAuthProviderId Reddit => new ProjectOAuthProviderId("reddit");
        public static ProjectOAuthProviderId Resend => new ProjectOAuthProviderId("resend");
        public static ProjectOAuthProviderId Roblox => new ProjectOAuthProviderId("roblox");
        public static ProjectOAuthProviderId Salesforce => new ProjectOAuthProviderId("salesforce");
        public static ProjectOAuthProviderId Slack => new ProjectOAuthProviderId("slack");
        public static ProjectOAuthProviderId Spotify => new ProjectOAuthProviderId("spotify");
        public static ProjectOAuthProviderId Strava => new ProjectOAuthProviderId("strava");
        public static ProjectOAuthProviderId Stripe => new ProjectOAuthProviderId("stripe");
        public static ProjectOAuthProviderId Supabase => new ProjectOAuthProviderId("supabase");
        public static ProjectOAuthProviderId Tiktok => new ProjectOAuthProviderId("tiktok");
        public static ProjectOAuthProviderId Tradeshift => new ProjectOAuthProviderId("tradeshift");
        public static ProjectOAuthProviderId TradeshiftBox => new ProjectOAuthProviderId("tradeshiftBox");
        public static ProjectOAuthProviderId Twitch => new ProjectOAuthProviderId("twitch");
        public static ProjectOAuthProviderId Vercel => new ProjectOAuthProviderId("vercel");
        public static ProjectOAuthProviderId Vipps => new ProjectOAuthProviderId("vipps");
        public static ProjectOAuthProviderId VippsSandbox => new ProjectOAuthProviderId("vippsSandbox");
        public static ProjectOAuthProviderId Vk => new ProjectOAuthProviderId("vk");
        public static ProjectOAuthProviderId Webflow => new ProjectOAuthProviderId("webflow");
        public static ProjectOAuthProviderId Wordpress => new ProjectOAuthProviderId("wordpress");
        public static ProjectOAuthProviderId Workos => new ProjectOAuthProviderId("workos");
        public static ProjectOAuthProviderId X => new ProjectOAuthProviderId("x");
        public static ProjectOAuthProviderId Yahoo => new ProjectOAuthProviderId("yahoo");
        public static ProjectOAuthProviderId Yammer => new ProjectOAuthProviderId("yammer");
        public static ProjectOAuthProviderId Yandex => new ProjectOAuthProviderId("yandex");
        public static ProjectOAuthProviderId Zoho => new ProjectOAuthProviderId("zoho");
        public static ProjectOAuthProviderId Zoom => new ProjectOAuthProviderId("zoom");
    }
}
