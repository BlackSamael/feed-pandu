using System;
using System.Collections;
using FeedPandu.Core;
using UnityEngine;

namespace FeedPandu.Backend
{
    /// <summary>
    /// Device-only stand-in used while BackendConfig has placeholders.
    /// ParentPrefs keeps the fake accounts; PlayerPrefs keeps progress.
    /// Never ship this as the live version: the assessment needs real logins.
    /// </summary>
    public class LocalBackend : IBackend
    {
        private const string ProgressKey = "feedpandu.progress.";

        public bool IsLive { get { return false; } }
        public string ModeLabel { get { return "LOCAL MODE (no keys yet)"; } }

        public IEnumerator SignIn(string email, string password, Action<AuthSession> onOk, Action<string> onError)
        {
            string key = "feedpandu.user." + email.Trim().ToLowerInvariant();
            string saved = PlayerPrefs.GetString(key, "");
            if (saved != "" && saved != password)
            {
                onError("Wrong password for this local account.");
                yield break;
            }
            if (saved == "")
            {
                PlayerPrefs.SetString(key, password);
                PlayerPrefs.Save();
            }
            onOk(new AuthSession
            {
                UserId = "local-" + email.Trim().ToLowerInvariant(),
                Email = email.Trim(),
                AccessToken = "local"
            });
        }

        public IEnumerator SignUp(string email, string password, Action<AuthSession> onOk, Action<string> onError)
        {
            return SignIn(email, password, onOk, onError);
        }

        public IEnumerator LoadProgress(string userId, string accessToken, Action<ProgressData> onOk, Action<string> onError)
        {
            string raw = PlayerPrefs.GetString(ProgressKey + userId, "");
            ProgressData data = string.IsNullOrEmpty(raw) ? new ProgressData() : JsonUtility.FromJson<ProgressData>(raw);
            if (data == null) data = new ProgressData();
            data.user_id = userId;
            onOk(data);
            yield break;
        }

        public IEnumerator SaveProgress(ProgressData data, string accessToken, Action onOk, Action<string> onError)
        {
            PlayerPrefs.SetString(ProgressKey + data.user_id, JsonUtility.ToJson(data));
            PlayerPrefs.Save();
            onOk();
            yield break;
        }
    }
}
