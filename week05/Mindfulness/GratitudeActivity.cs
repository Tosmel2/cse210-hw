using System;
using System.Collections.Generic;

namespace MindfulnessProgram
{
    public class GratitudeActivity : Activity
    {
        private List<string> _groundingSteps;

        public GratitudeActivity() : base(
            "Sensory Grounding Activity",
            "This activity will help anchor you in the present moment by guiding you through your physical senses to calm racing thoughts.")
        {
            _groundingSteps = new List<string>
            {
                "Focus on your sight: Silently name 5 things you can see around you right now...",
                "Focus on touch: Notice 4 things you can physically feel (your feet on the floor, the texture of your clothes)...",
                "Focus on hearing: Listen carefully for 3 distinct sounds in your environment...",
                "Focus on smell: Take a slow breath and notice 2 scents in the air...",
                "Focus on gratitude: Think of 1 thing about your body or health you are grateful for today..."
            };
        }

        public void Run()
        {
            DisplayStartingMessage();

            int stepDuration = Math.Max(3, GetDuration() / _groundingSteps.Count);
            DateTime endTime = DateTime.Now.AddSeconds(GetDuration());

            foreach (string step in _groundingSteps)
            {
                if (DateTime.Now >= endTime) break;

                Console.WriteLine($"\n{step}");
                ShowSpinner(stepDuration);
            }

            DisplayEndingMessage();
        }
    }
}