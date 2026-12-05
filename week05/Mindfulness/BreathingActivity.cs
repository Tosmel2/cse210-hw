using System;
using System.Threading;

namespace MindfulnessProgram
{
    public class BreathingActivity : Activity
    {
        public BreathingActivity() : base(
            "Breathing Activity",
            "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.")
        {
        }

        public void Run()
        {
            DisplayStartingMessage();

            DateTime startTime = DateTime.Now;
            DateTime endTime = startTime.AddSeconds(GetDuration());

            while (DateTime.Now < endTime)
            {
                Console.Write("\nBreathe in...  ");
                ShowDynamicBreath(4, true);

                if (DateTime.Now >= endTime) break;

                Console.Write("\nNow breathe out... ");
                ShowDynamicBreath(6, false);
                Console.WriteLine();
            }

            DisplayEndingMessage();
        }

        // Exceeding Requirement: Visual expanding/contracting breath indicator
        private void ShowDynamicBreath(int seconds, bool inhale)
        {
            for (int i = seconds; i > 0; i--)
            {
                int barLength = inhale ? (seconds - i + 1) * 3 : i * 3;
                string bar = new string('█', barLength);
                string display = $"{i} [{bar,-18}]";
                
                Console.Write(display);
                Thread.Sleep(1000);
                
                string clear = new string('\b', display.Length) + new string(' ', display.Length) + new string('\b', display.Length);
                Console.Write(clear);
            }
        }
    }
}