class BreathingActivity : Activity
{
    public BreathingActivity()
        : base(
            "Breathing",
            "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.")
    {
    }

    public void Run()
    {
        DisplayStartingMessage();

        DateTime endTime = DateTime.Now.AddSeconds(Duration);
        while (DateTime.Now < endTime)
        {
            Console.Write("Breathe in...");
            ShowCountDown(Math.Min(5, GetRemainingSeconds(endTime)));
            Console.WriteLine();

            if (DateTime.Now < endTime)
            {
                Console.Write("Breathe out...");
                ShowCountDown(Math.Min(5, GetRemainingSeconds(endTime)));
                Console.WriteLine();
            }
        }

        DisplayEndingMessage();
    }
}
