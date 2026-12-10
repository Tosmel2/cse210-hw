using System;

// EXCEEDING REQUIREMENTS REPORT (100% Target):
// 1. Leveling System & Quest Titles: Players earn levels every 500 points and
//    unlock fantasy quest ranks (Novice Seeker -> Wayfarer -> Guardian of
//    Light -> Quest Champion -> Eternal Exemplar), displayed alongside score.
// 2. Negative Goals (NegativeGoal): Allows users to track bad habits or setbacks
//    that deduct points when recorded, encouraging accountability alongside growth.
// 3. Streak Counter: Tracks consecutive positive recorded events across goals
//    and displays the current streak in the player status header.


namespace EternalQuest
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            GoalManager manager = new GoalManager();
            manager.Start();
        }
    }
}
