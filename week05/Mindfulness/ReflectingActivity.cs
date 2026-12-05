class ReflectingActivity : Activity
{
    private List<string> _prompts;
    private List<string> _questions;

    public ReflectingActivity()
        : base(
            "Reflection",
            "This activity will help you reflect on times in your life when you have shown strength and resilience.")
    {
        _prompts = new List<string>
        {
            "Think of a time when you stood up for someone else",
            "Think of a time when you did something difficult",
            "Think of a time when you helped someone in need",
            "Think of a time when you accomplished something important"
        };

        _questions = new List<string>
        {
            "Why was this experience meaningful to you?",
            "What did you learn about yourself?",
            "How did you feel during this experience?",
            "What made this experience possible?",
            "What could you learn from this experience?",
            "How can you use what you learned in the future?"
        };
    }

    public void Run()
    {
        DisplayStartingMessage();
        DateTime endTime = DateTime.Now.AddSeconds(Duration);
        DisplayPrompt(endTime);
        DisplayQuestions(endTime);
        DisplayEndingMessage();
    }

    public string GetRandomPrompt()
    {
        return _prompts[Random.Shared.Next(_prompts.Count)];
    }

    public string GetRandomQuestion()
    {
        return _questions[Random.Shared.Next(_questions.Count)];
    }

    public void DisplayPrompt(DateTime endTime)
    {
        if (DateTime.Now >= endTime)
        {
            return;
        }

        Console.WriteLine("\nConsider the following prompt:");
        Console.WriteLine($"\n--- {GetRandomPrompt()} ---");
        Console.WriteLine("\nTake a moment to think about it.");
        PauseForSeconds(Math.Min(5, GetRemainingSeconds(endTime)));

        if (DateTime.Now >= endTime)
        {
            return;
        }

        Console.WriteLine("Now ponder on each of the following questions as they relate to this experience.");
    }

    public void DisplayQuestions(DateTime endTime)
    {
        while (DateTime.Now < endTime)
        {
            Console.WriteLine($"\n> {GetRandomQuestion()}");
            int pauseSeconds = Math.Min(8, GetRemainingSeconds(endTime));
            if (pauseSeconds > 0)
            {
                PauseForSeconds(pauseSeconds);
            }
        }
    }
}
