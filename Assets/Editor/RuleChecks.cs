#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using FeedPandu.Core;
using UnityEditor;
using UnityEngine;

namespace FeedPandu.EditorTools
{
    public static class RuleChecks
    {
        private const int SeedCount = 200;

        [MenuItem("Feed Pandu/4. Check game rules", false, 4)]
        public static void CheckGameRules()
        {
            bool fiveRounds = true;
            bool targetPermutation = true;
            bool firstRound = true;
            bool bananaLimit = true;
            bool removeAtZero = true;
            bool commitResults = true;
            bool advanceRound = true;
            bool resumeRound = true;
            int nonSequentialOrders = 0;

            for (int seed = 0; seed < SeedCount; seed++)
            {
                GameRules rules = new GameRules();
                rules.StartSession(new System.Random(seed), 0);

                bool[] seenTargets = new bool[GameRules.TargetMax + 1];
                int[] order = new int[GameRules.RoundsPerSession];
                int roundsPlayed = 0;

                for (int expectedRound = 1; expectedRound <= GameRules.RoundsPerSession; expectedRound++)
                {
                    int target = rules.Target;
                    order[roundsPlayed] = target;
                    roundsPlayed++;

                    if (target < GameRules.TargetMin || target > GameRules.TargetMax || seenTargets[target])
                    {
                        targetPermutation = false;
                    }
                    else
                    {
                        seenTargets[target] = true;
                    }

                    if (expectedRound == 1)
                    {
                        if (rules.RoundNumber != 1 || target < 1 || target > 5)
                        {
                            firstRound = false;
                        }

                        if (rules.RemoveBanana()) removeAtZero = false;

                        for (int banana = 0; banana < GameRules.BananasInTray; banana++)
                        {
                            if (!rules.AddBanana()) bananaLimit = false;
                        }
                        if (rules.AddBanana() || rules.OnPlate != GameRules.BananasInTray) bananaLimit = false;

                        rules.ClearPlate();
                        if (rules.Commit() != FeedResult.TooFew) commitResults = false;

                        for (int banana = 0; banana < target + 1; banana++)
                        {
                            if (!rules.AddBanana()) commitResults = false;
                        }
                        if (rules.Commit() != FeedResult.TooMany) commitResults = false;

                        rules.ClearPlate();
                        for (int banana = 0; banana < target; banana++)
                        {
                            if (!rules.AddBanana()) commitResults = false;
                        }
                        int starsBeforeCorrectCommit = rules.Stars;
                        if (rules.Commit() != FeedResult.Correct || rules.Stars != starsBeforeCorrectCommit + 1)
                        {
                            commitResults = false;
                        }
                    }

                    bool finished = rules.AdvanceRound();
                    if (finished != (expectedRound == GameRules.RoundsPerSession)) advanceRound = false;
                }

                if (GameRules.RoundsPerSession != 5 || roundsPlayed != 5) fiveRounds = false;
                for (int target = GameRules.TargetMin; target <= GameRules.TargetMax; target++)
                {
                    if (!seenTargets[target]) targetPermutation = false;
                }

                bool sequential = order.Length == 5;
                for (int round = 0; round < order.Length; round++)
                {
                    if (order[round] != round + 1) sequential = false;
                }
                if (!sequential) nonSequentialOrders++;

                GameRules resumeAtThree = new GameRules();
                resumeAtThree.StartSession(new System.Random(seed), 2);
                if (resumeAtThree.RoundNumber != 3) resumeRound = false;

                try
                {
                    GameRules resumeAtLast = new GameRules();
                    resumeAtLast.StartSession(new System.Random(seed), 99);
                    if (resumeAtLast.RoundNumber != GameRules.RoundsPerSession) resumeRound = false;
                }
                catch (Exception)
                {
                    resumeRound = false;
                }
            }

            List<string> failures = new List<string>();
            ReportCheck("session has exactly 5 rounds", fiveRounds, failures);
            ReportCheck("session targets are 1 through 5 exactly once", targetPermutation, failures);
            ReportCheck("first round is RoundNumber 1 with Target 1 through 5", firstRound, failures);
            ReportCheck("AddBanana stops at 6 and then returns false", bananaLimit, failures);
            ReportCheck("RemoveBanana returns false at 0", removeAtZero, failures);
            ReportCheck("Commit reports TooFew, TooMany, Correct, and increments Stars", commitResults, failures);
            ReportCheck("AdvanceRound returns true only after the 5th round", advanceRound, failures);
            ReportCheck("StartSession resumes at round 3 and clamps 99 to the last round", resumeRound, failures);
            ReportCheck("at least 190 of 200 orders are shuffled", nonSequentialOrders >= 190, failures);

            Debug.Log(failures.Count == 0
                ? "RULES: all checks passed"
                : "RULES: failures: " + string.Join("; ", failures.ToArray()));
        }

        private static void ReportCheck(string name, bool passed, List<string> failures)
        {
            Debug.Log("RULES: " + name + (passed ? " - PASS" : " - FAIL"));
            if (!passed) failures.Add(name);
        }
    }
}
#endif
