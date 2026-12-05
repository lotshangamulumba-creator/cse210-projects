class Activity
{
    private string _name;
    private string _description;
    private int _duration;

    protected int Duration => _duration;

    public Activity(string name, string description)
    {
        _name = name;
        _description = description;
    }

    public void DisplayStartingMessage()
    {
        Console.Clear();
        Console.WriteLine($"Welcome to the {_name} Activity.\n");
        Console.WriteLine(_description);

        while (true)
        {
            Console.Write("\nHow long, in seconds, would you like for your session? ");
            if (int.TryParse(Console.ReadLine(), out _duration) && _duration > 0)
            {
                break;
            }
            Console.WriteLine("Please enter a positive whole number.");
        }

        Console.WriteLine("\nGet ready...");
        ShowSpinner(3);
    }

    public void DisplayEndingMessage()
    {
        Console.WriteLine("\nWell done!!");
        ShowSpinner(2);
        Console.WriteLine($"\nYou have completed {_duration} seconds of the {_name} Activity.");
        ShowSpinner(3);
    }

    public void ShowSpinner(int seconds)
    {
        char[] animation = { '|', '/', '-', '\\' };
        DateTime endTime = DateTime.Now.AddSeconds(seconds);
        int index = 0;
        while (DateTime.Now < endTime)
        {
            Console.Write(animation[index % animation.Length]);
            Thread.Sleep(250);
            Console.Write("\b \b");
            index++;
        }
    }

    public void ShowCountDown(int seconds)
    {
        for (int remaining = seconds; remaining > 0; remaining--)
        {
            Console.Write(remaining);
            Thread.Sleep(1000);
            Console.Write("\b \b");
        }
    }

    protected void PauseForSeconds(int seconds)
    {
        DateTime endTime = DateTime.Now.AddSeconds(seconds);
        while (DateTime.Now < endTime)
        {
            Console.Write(".");
            Thread.Sleep(250);
            Console.Write("\b ");
        }
    }
    protected int GetRemainingSeconds(DateTime endTime)
    {
        double remaining = (endTime - DateTime.Now).TotalSeconds;
        return remaining <= 0 ? 0 : (int)Math.Ceiling(remaining);
    }

    protected List<string> GetTimedResponses(DateTime endTime)
    {
        List<string> responses = new List<string>();
        Console.WriteLine("\nStart listing items. Press Enter after each one:");

        while (DateTime.Now < endTime)
        {
            if (Console.KeyAvailable)
            {
                string response = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(response))
                {
                    responses.Add(response);
                }
            }
            else
            {
                Thread.Sleep(100);
            }
        }

        return responses;
    }
}
