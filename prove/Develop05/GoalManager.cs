class GoalManager
{
    private List<Goal> _goals;
    private long _score;
    private const int PointsPerLevel = 500;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public void Start()
    {
        Console.WriteLine("Eternal Quest");

        while (true)
        {
            DisplayPlayerInfo();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");

            switch (ReadInput("Select a choice from the menu: "))
            {
                case "1":
                    CreateGoal();
                    break;
                case "2":
                    ListGoalDetails();
                    break;
                case "3":
                    SaveGoals();
                    break;
                case "4":
                    LoadGoals();
                    break;
                case "5":
                    RecordEvent();
                    break;
                case "6":
                case null:
                    return;
                default:
                    Console.WriteLine("Please select an option from 1 to 6.");
                    break;
            }
        }
    }

    private void DisplayPlayerInfo()
    {
        long level = _score / PointsPerLevel + 1;
        long pointsToNextLevel = PointsPerLevel - _score % PointsPerLevel;
        Console.WriteLine($"\nYou have {_score} points.");
        Console.WriteLine($"Level {level} ({pointsToNextLevel} points to the next level)\n");
    }

    private void ListGoalNames()
    {
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {_goals[i].GetName()}");
        }
    }

    private void ListGoalDetails()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You have no goals yet.");
            return;
        }

        Console.WriteLine("Your goals:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    private void CreateGoal()
    {
        Console.WriteLine("The types of goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        int? type = ReadNumber("Which type of goal would you like to create? ", 1, 3);
        if (type == null)
        {
            return;
        }

        string name = ReadInput("What is the name of your goal? ");
        if (string.IsNullOrWhiteSpace(name) || name.Contains('\t'))
        {
            Console.WriteLine("Enter a goal name without tabs.");
            return;
        }

        string description = ReadInput("What is a short description of it? ");
        if (description == null || description.Contains('\t'))
        {
            Console.WriteLine("Enter a description without tabs.");
            return;
        }

        int? points = ReadNumber("How many points is it worth? ", 1);
        if (points == null)
        {
            return;
        }

        switch (type)
        {
            case 1:
                _goals.Add(new SimpleGoal(name, description, points.Value));
                break;
            case 2:
                _goals.Add(new EternalGoal(name, description, points.Value));
                break;
            case 3:
                int? target = ReadNumber("How many times do you need to complete it? ", 1);
                if (target == null)
                {
                    return;
                }

                int? bonus = ReadNumber("What is the bonus for reaching the target? ",
                    0, int.MaxValue - points.Value);
                if (bonus == null)
                {
                    return;
                }

                _goals.Add(new ChecklistGoal(name, description, points.Value, target.Value, bonus.Value));
                break;
        }

        Console.WriteLine("Goal added.");
    }

    private void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You have no goals yet.");
            return;
        }

        Console.WriteLine("Your goals:");
        ListGoalNames();
        int? choice = ReadNumber("Which goal did you accomplish? ", 1, _goals.Count);
        if (choice == null)
        {
            return;
        }

        Goal goal = _goals[choice.Value - 1];
        if (goal.IsComplete())
        {
            Console.WriteLine("That goal is already complete.");
            return;
        }

        int points = goal.RecordEvent();
        _score += points;
        Console.WriteLine($"You earned {points} points!");
    }

    private void SaveGoals()
    {
        string filename = ReadInput("What is the filename? ");
        if (string.IsNullOrWhiteSpace(filename))
        {
            return;
        }

        try
        {
            List<string> lines = new List<string>();
            lines.Add(_score.ToString());
            foreach (Goal goal in _goals)
            {
                lines.Add(goal.GetStringRepresentation());
            }

            File.WriteAllLines(filename, lines);
            Console.WriteLine("Goals saved.");
        }
        catch (Exception error) when (error is IOException || error is UnauthorizedAccessException
            || error is ArgumentException)
        {
            Console.WriteLine($"Could not save goals. {error.Message}");
        }
    }

    private void LoadGoals()
    {
        string filename = ReadInput("What is the filename? ");
        if (string.IsNullOrWhiteSpace(filename))
        {
            return;
        }

        try
        {
            string[] lines = File.ReadAllLines(filename);
            if (lines.Length == 0 || !long.TryParse(lines[0], out long score) || score < 0)
            {
                Console.WriteLine("The save file does not contain a valid score.");
                return;
            }

            List<Goal> goals = new List<Goal>();
            for (int i = 1; i < lines.Length; i++)
            {
                Goal goal = ReadGoal(lines[i]);
                if (goal == null)
                {
                    Console.WriteLine($"The save file has an invalid goal on line {i + 1}.");
                    return;
                }

                goals.Add(goal);
            }

            _score = score;
            _goals = goals;
            Console.WriteLine("Goals loaded.");
        }
        catch (Exception error) when (error is IOException || error is UnauthorizedAccessException
            || error is ArgumentException)
        {
            Console.WriteLine($"Could not load goals. {error.Message}");
        }
    }

    private static Goal ReadGoal(string line)
    {
        string[] parts = line.Split('\t');
        if (parts.Length < 4 || string.IsNullOrWhiteSpace(parts[1])
            || !int.TryParse(parts[3], out int points) || points < 1)
        {
            return null;
        }

        string name = parts[1];
        string description = parts[2];

        switch (parts[0])
        {
            case "SimpleGoal" when parts.Length == 5 && bool.TryParse(parts[4], out bool complete):
                return new SimpleGoal(name, description, points, complete);
            case "EternalGoal" when parts.Length == 4:
                return new EternalGoal(name, description, points);
            case "ChecklistGoal" when parts.Length == 7
                && int.TryParse(parts[4], out int target) && target > 0
                && int.TryParse(parts[5], out int bonus) && bonus >= 0 && bonus <= int.MaxValue - points
                && int.TryParse(parts[6], out int completed) && completed >= 0 && completed <= target:
                return new ChecklistGoal(name, description, points, target, bonus, completed);
            default:
                return null;
        }
    }

    private static string ReadInput(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine()?.Trim();
    }

    private static int? ReadNumber(string prompt, int minimum, int maximum = int.MaxValue)
    {
        string input = ReadInput(prompt);
        while (input != null)
        {
            if (int.TryParse(input, out int number) && number >= minimum && number <= maximum)
            {
                return number;
            }

            input = ReadInput($"Enter a whole number from {minimum} to {maximum}: ");
        }

        return null;
    }
}
