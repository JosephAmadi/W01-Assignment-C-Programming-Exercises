using System;

public class BreathingActivity : Activity
{
    public BreathingActivity()
        : base("Breathing Activity", "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.")
    {
    }

    public void Run()
    {
        DisplayStartingMessage();
        DateTime startTime = DateTime.Now;
        bool breatheIn = true;

        while (GetRemainingSeconds(startTime) > 0)
        {
            if (breatheIn)
            {
                Console.Write("Breathe in... ");
            }
            else
            {
                Console.Write("Breathe out... ");
            }

            int pauseLength = Math.Min(4, GetRemainingSeconds(startTime));
            ShowCountDown(pauseLength);
            breatheIn = !breatheIn;
        }

        DisplayEndingMessage();
    }
}
