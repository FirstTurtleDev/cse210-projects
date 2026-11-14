class ReflectionActivity : Activity
{
    private Random _random = new Random();
    private List<string> _prompts = new List<string>
    {
        "Think of a time when you stood up for someone else.",
        "Think of a time when you did something really difficult.",
        "Think of a time when you helped someone in need.",
        "Think of a time when you did something truly selfless."
    };
    private List<string> _questions = new List<string>
    {
        "Why was this experience meaningful to you?",
        "Have you ever done anything like this before?",
        "How did you get started?",
        "How did you feel when it was complete?",
        "What made this time different than other times when you were not as successful?",
        "What is your favorite thing about this experience?",
        "What could you learn from this experience that applies to other situations?",
        "What did you learn about yourself through this experience?",
        "How can you keep this experience in mind in the future?"
    };

    public ReflectionActivity() : base("Reflection",
        "This activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognize the power you have and how you can use it in other aspects of your life.")
    {
    }

    public void Run()
    {
        DisplayStartingMessage();
        Console.WriteLine("\nConsider the following prompt:");
        Console.WriteLine($"\n--- {_prompts[_random.Next(_prompts.Count)]} ---");
        Console.Write("\nWhen you have something in mind, press enter to continue. ");
        Console.ReadLine();
        Console.WriteLine("\nNow ponder each of the following questions as they relate to this experience.");
        Console.Write("You may begin in: ");
        ShowCountDown(5);
        Console.WriteLine("\n");

        DateTime endTime = DateTime.Now.AddSeconds(GetDuration());
        while (DateTime.Now < endTime)
        {
            Console.Write($"> {_questions[_random.Next(_questions.Count)]} ");
            int seconds = Math.Min(10, (int)Math.Ceiling((endTime - DateTime.Now).TotalSeconds));
            ShowSpinner(seconds);
            Console.WriteLine();
        }

        DisplayEndingMessage();
    }
}
