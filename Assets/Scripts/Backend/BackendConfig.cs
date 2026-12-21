namespace FeedPandu.Backend
{
    /// <summary>
    /// The two values you paste in yourself (see docs/SETUP.md step 3):
    /// Supabase dashboard > Project Settings > API.
    /// While either value still says PASTE_, the game runs in LOCAL MODE:
    /// login and progress stay on the device and a yellow banner says so.
    /// The anon key is public by design; never put the service_role key here.
    /// </summary>
    public static class BackendConfig
    {
        public const string SupabaseUrl = "https://zaattusalsblcdyvoctx.supabase.co";          // e.g. https://abcdefghijkl.supabase.co
        public const string SupabaseAnonKey = "sb_publishable_KQ0LWpqXhsP5fkMSp_Lhlw_bAp2mByf"; // the long anon / public key

        public static bool IsConfigured
        {
            get
            {
                return !string.IsNullOrEmpty(SupabaseUrl)
                       && !string.IsNullOrEmpty(SupabaseAnonKey)
                       && !SupabaseUrl.Contains("PASTE_")
                       && !SupabaseAnonKey.Contains("PASTE_");
            }
        }
    }
}
