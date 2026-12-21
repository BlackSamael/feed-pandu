using System;

namespace FeedPandu.Core
{
    /// <summary>
    /// One row of child progress. Field names match the Supabase table columns
    /// exactly, because JsonUtility maps field names to JSON keys 1:1.
    /// Table: public.progress (see docs/SETUP.md for the SQL).
    /// </summary>
    [Serializable]
    public class ProgressData
    {
        public string user_id = "";
        public string child_name = "";
        public int total_stars;
        public int rounds_completed;
        public int bananas_fed;
        public int sessions_completed;
        public int session_rounds_done;
        public string last_played_at = "";

        public ProgressData Clone()
        {
            return new ProgressData
            {
                user_id = user_id,
                child_name = child_name,
                total_stars = total_stars,
                rounds_completed = rounds_completed,
                bananas_fed = bananas_fed,
                sessions_completed = sessions_completed,
                session_rounds_done = session_rounds_done,
                last_played_at = last_played_at
            };
        }

        public static string Now()
        {
            return DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ");
        }
    }
}
