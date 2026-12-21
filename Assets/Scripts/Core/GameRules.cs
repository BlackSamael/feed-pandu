using System;
using System.Collections.Generic;

namespace FeedPandu.Core
{
    /// <summary>What happened when the child pressed "Feed Pandu".</summary>
    public enum FeedResult
    {
        Correct,
        TooFew,
        TooMany
    }

    /// <summary>
    /// Pure game rules: no UnityEngine, no networking, easy to unit test.
    /// A session is five rounds; the numbers 1..5 appear once each, in a
    /// shuffled order, so every round asks for a different number.
    /// </summary>
    public class GameRules
    {
        public const int RoundsPerSession = 5;
        public const int BananasInTray = 6;
        public const int TargetMin = 1;
        public const int TargetMax = 5;

        private readonly List<int> targets = new List<int>();

        public int RoundIndex { get; private set; }
        public int OnPlate { get; private set; }
        public int Stars { get; private set; }
        public int BananasFed { get; private set; }

        public int RoundNumber
        {
            get { return RoundIndex + 1; }
        }

        public int Target
        {
            get { return targets[RoundIndex]; }
        }

        public bool SessionFinished
        {
            get { return RoundIndex >= targets.Count; }
        }

        public void StartSession(System.Random rng, int resumeAtRound)
        {
            targets.Clear();
            for (int n = TargetMin; n <= TargetMax; n++) targets.Add(n);
            // Fisher-Yates shuffle
            for (int i = targets.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                int tmp = targets[i];
                targets[i] = targets[j];
                targets[j] = tmp;
            }
            RoundIndex = Math.Max(0, Math.Min(resumeAtRound, targets.Count - 1));
            OnPlate = 0;
            Stars = 0;
            BananasFed = 0;
        }

        /// <summary>Puts one banana on the plate. Returns false when the plate is full.</summary>
        public bool AddBanana()
        {
            if (OnPlate >= BananasInTray) return false;
            OnPlate++;
            BananasFed++;
            return true;
        }

        /// <summary>Takes one banana back off the plate.</summary>
        public bool RemoveBanana()
        {
            if (OnPlate <= 0) return false;
            OnPlate--;
            return true;
        }

        public FeedResult Commit()
        {
            if (OnPlate < Target) return FeedResult.TooFew;
            if (OnPlate > Target) return FeedResult.TooMany;
            Stars++;
            return FeedResult.Correct;
        }

        /// <summary>Clears the plate, ready for another try at the same round.</summary>
        public void ClearPlate()
        {
            OnPlate = 0;
        }

        /// <summary>Moves to the next round. Returns true when the session is over.</summary>
        public bool AdvanceRound()
        {
            RoundIndex++;
            OnPlate = 0;
            return SessionFinished;
        }

        public int RoundTargetsHash()
        {
            int hash = 17;
            for (int i = 0; i < targets.Count; i++) hash = hash * 31 + targets[i];
            return hash;
        }
    }
}
