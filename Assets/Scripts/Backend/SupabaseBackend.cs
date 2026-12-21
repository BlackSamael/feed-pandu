using System;
using System.Collections;
using System.Text;
using FeedPandu.Core;
using UnityEngine;
using UnityEngine.Networking;

namespace FeedPandu.Backend
{
    /// <summary>
    /// Supabase over plain REST with UnityWebRequest. No JS plugin, no SDK.
    ///   sign up  : POST /auth/v1/signup
    ///   sign in  : POST /auth/v1/token?grant_type=password
    ///   load     : GET  /rest/v1/progress?user_id=eq.{uid}&select=*
    ///   save     : POST /rest/v1/progress   (Prefer: resolution=merge-duplicates = upsert)
    /// </summary>
    public class SupabaseBackend : IBackend
    {
        private readonly string baseUrl;
        private readonly string anonKey;

        public SupabaseBackend(string url, string anonKey)
        {
            this.baseUrl = (url ?? "").TrimEnd('/');
            this.anonKey = anonKey ?? "";
        }

        public bool IsLive { get { return true; } }
        public string ModeLabel { get { return "Supabase"; } }

        [Serializable]
        private class AuthUser
        {
            public string id;
            public string email;
        }

        [Serializable]
        private class AuthResponse
        {
            public string access_token;
            public string refresh_token;
            public AuthUser user;
            public string error;
            public string error_description;
            public string msg;
            public string message;
        }

        [Serializable]
        private class ProgressRows
        {
            public ProgressData[] rows;
        }

        // ---------------------------------------------------------------- auth

        public IEnumerator SignUp(string email, string password, Action<AuthSession> onOk, Action<string> onError)
        {
            string body = "{\"email\":" + Quote(email) + ",\"password\":" + Quote(password) + "}";
            UnityWebRequest req = NewRequest(baseUrl + "/auth/v1/signup", "POST", body, null);
            yield return req.SendWebRequest();
            HandleAuth(req, onOk, onError, "Account created. Check your email to confirm it, or turn off email confirmation in Supabase > Authentication > Providers > Email.");
            req.Dispose();
        }

        public IEnumerator SignIn(string email, string password, Action<AuthSession> onOk, Action<string> onError)
        {
            string body = "{\"email\":" + Quote(email) + ",\"password\":" + Quote(password) + "}";
            UnityWebRequest req = NewRequest(baseUrl + "/auth/v1/token?grant_type=password", "POST", body, null);
            yield return req.SendWebRequest();
            HandleAuth(req, onOk, onError, null);
            req.Dispose();
        }

        private void HandleAuth(UnityWebRequest req, Action<AuthSession> onOk, Action<string> onError, string noTokenHint)
        {
            if (req.result != UnityWebRequest.Result.Success)
            {
                onError(DescribeError(req));
                return;
            }
            AuthResponse parsed = null;
            try
            {
                parsed = JsonUtility.FromJson<AuthResponse>(req.downloadHandler.text);
            }
            catch (Exception)
            {
                onError("Unexpected reply from the login service.");
                return;
            }
            if (parsed == null || parsed.user == null)
            {
                onError("Unexpected reply from the login service.");
                return;
            }
            if (string.IsNullOrEmpty(parsed.access_token))
            {
                onError(noTokenHint ?? "This account is not ready to log in yet.");
                return;
            }
            onOk(new AuthSession
            {
                UserId = parsed.user.id,
                Email = parsed.user.email,
                AccessToken = parsed.access_token
            });
        }

        // ------------------------------------------------------------ progress

        public IEnumerator LoadProgress(string userId, string accessToken, Action<ProgressData> onOk, Action<string> onError)
        {
            string url = baseUrl + "/rest/v1/progress?select=*&user_id=eq." + UnityWebRequest.EscapeURL(userId);
            UnityWebRequest req = NewRequest(url, "GET", null, accessToken);
            yield return req.SendWebRequest();
            if (req.result != UnityWebRequest.Result.Success)
            {
                onError(DescribeError(req));
                req.Dispose();
                yield break;
            }
            ProgressData data = null;
            string text = req.downloadHandler.text;
            try
            {
                if (!string.IsNullOrEmpty(text) && text.Trim() != "[]")
                {
                    ProgressRows rows = JsonUtility.FromJson<ProgressRows>("{\"rows\":" + text + "}");
                    if (rows != null && rows.rows != null && rows.rows.Length > 0) data = rows.rows[0];
                }
            }
            catch (Exception)
            {
                // fall through to a fresh row
            }
            if (data == null) data = new ProgressData();
            data.user_id = userId;
            req.Dispose();
            onOk(data);
        }

        public IEnumerator SaveProgress(ProgressData data, string accessToken, Action onOk, Action<string> onError)
        {
            string body = JsonUtility.ToJson(data);
            UnityWebRequest req = NewRequest(baseUrl + "/rest/v1/progress", "POST", body, accessToken);
            req.SetRequestHeader("Prefer", "resolution=merge-duplicates,return=minimal");
            yield return req.SendWebRequest();
            if (req.result != UnityWebRequest.Result.Success)
            {
                onError(DescribeError(req));
                req.Dispose();
                yield break;
            }
            req.Dispose();
            onOk();
        }

        // -------------------------------------------------------------- helpers

        private UnityWebRequest NewRequest(string url, string method, string body, string accessToken)
        {
            UnityWebRequest req;
            if (method == "GET")
            {
                req = UnityWebRequest.Get(url);
            }
            else
            {
                req = new UnityWebRequest(url, method);
                req.downloadHandler = new DownloadHandlerBuffer();
                if (body != null)
                {
                    byte[] payload = Encoding.UTF8.GetBytes(body);
                    req.uploadHandler = new UploadHandlerRaw(payload);
                    req.SetRequestHeader("Content-Type", "application/json");
                }
            }
            req.SetRequestHeader("apikey", anonKey);
            if (!string.IsNullOrEmpty(accessToken))
            {
                req.SetRequestHeader("Authorization", "Bearer " + accessToken);
            }
            req.timeout = 20;
            return req;
        }

        private static string DescribeError(UnityWebRequest req)
        {
            string text = req.downloadHandler != null ? req.downloadHandler.text : "";
            string detail = "";
            if (!string.IsNullOrEmpty(text))
            {
                try
                {
                    AuthResponse parsed = JsonUtility.FromJson<AuthResponse>(text);
                    if (parsed != null)
                    {
                        if (!string.IsNullOrEmpty(parsed.error_description)) detail = parsed.error_description;
                        else if (!string.IsNullOrEmpty(parsed.msg)) detail = parsed.msg;
                        else if (!string.IsNullOrEmpty(parsed.message)) detail = parsed.message;
                        else if (!string.IsNullOrEmpty(parsed.error)) detail = parsed.error;
                    }
                }
                catch (Exception)
                {
                    detail = text.Length > 160 ? text.Substring(0, 160) : text;
                }
            }
            if (string.IsNullOrEmpty(detail)) detail = req.error ?? "Request failed.";
            return "(" + req.responseCode + ") " + detail;
        }

        private static string Quote(string value)
        {
            if (value == null) return "\"\"";
            StringBuilder sb = new StringBuilder("\"");
            foreach (char c in value)
            {
                if (c == '"' || c == '\\') sb.Append('\\');
                if (c == '\n') { sb.Append("\\n"); continue; }
                sb.Append(c);
            }
            sb.Append('"');
            return sb.ToString();
        }
    }
}
