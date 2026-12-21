using System;
using System.Collections;
using FeedPandu.Core;

namespace FeedPandu.Backend
{
    /// <summary>A signed-in parent.</summary>
    public class AuthSession
    {
        public string UserId;
        public string Email;
        public string AccessToken;
    }

    /// <summary>
    /// Everything the game needs from a backend. SupabaseBackend talks to
    /// Supabase over REST; LocalBackend keeps everything on the device so the
    /// project runs before you have keys.
    /// </summary>
    public interface IBackend
    {
        bool IsLive { get; }
        string ModeLabel { get; }

        IEnumerator SignIn(string email, string password, Action<AuthSession> onOk, Action<string> onError);
        IEnumerator SignUp(string email, string password, Action<AuthSession> onOk, Action<string> onError);
        IEnumerator LoadProgress(string userId, string accessToken, Action<ProgressData> onOk, Action<string> onError);
        IEnumerator SaveProgress(ProgressData data, string accessToken, Action onOk, Action<string> onError);
    }
}
