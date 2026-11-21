class Goals
{
    private List<BaseGoal> _goals;
    private string _fileName;
    private int _totalScore;
    public Goals()
    {
        _goals = new List<BaseGoal>();
        _fileName = "";
        _totalScore = 0;
        
    }
    public void AddGoal(BaseGoal goal)
    {
        _goals.Add(goal);
    }

    public void DisplayGoals()
    {
        int number = 1;
        foreach(BaseGoal goal in _goals)
        {
            Console.WriteLine($"{number}. {goal.GetConsoleString()}");
            number++;
        }
    }

    public void DisplayScore()
    {
        Console.WriteLine($"You have {_totalScore} points.");
    }

    public void RecordEvent()
    {
        DisplayGoals();
        Console.WriteLine("Which goal did you accomplish?");
        int choice;
        while(!int.TryParse(Console.ReadLine(), out choice))
        {
            Console.WriteLine("That is not a number. Please try again!");
        }

        int index = choice - 1;

        if (index <0 || index >= _goals.Count)
        {
            Console.WriteLine("That goal doesn't exist!");
            return;
        }
        int points = _goals[index].RecordEvent();
        _totalScore += points;
        Console.WriteLine($"You earned {points} points!");
        
    }

    private void ObtainFileName(string prompt)
    {
        Console.WriteLine(prompt);
        _fileName = Console.ReadLine();
    }
    public void SaveGoals()
    {
        ObtainFileName("What is the filename to save to?");
        using (StreamWriter writer = new StreamWriter(_fileName))
        {
            writer.WriteLine(_totalScore);
            foreach(BaseGoal goal in _goals)
            {
                writer.WriteLine(goal.GetFileSystemString());
            }
        }
    }

    public void LoadGoals()
    {
        ObtainFileName("What is the filename to load? ");
        // Console.WriteLine(Path.GetFullPath(_fileName));
        if (!File.Exists(_fileName))
        {
            Console.WriteLine("That file does not exist!");
            return;
        }

        string [] lines = File.ReadAllLines(_fileName);

        _totalScore = int.Parse(lines[0]);
        _goals.Clear();

        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split('|');
            string type = parts[0];

            switch (type)
            {
                case "SimpleGoal":
                    AddGoal(new SimpleGoal(
                        parts[1],
                        parts[2],
                        int.Parse(parts[3]),
                        bool.Parse(parts[4])));
                    break;
                case "EternalGoal":
                    AddGoal(new EternalGoal(
                        parts[1],
                        parts[2],
                        int.Parse(parts[3]),
                        bool.Parse(parts[4]),
                        int.Parse(parts[5])));
                    break;

                case "ChecklistGoal":
                    AddGoal(new ChecklistGoal(
                        parts[1],
                        parts[2],
                        int.Parse(parts[3]),
                        bool.Parse(parts[4]),
                        int.Parse(parts[5]),
                        int.Parse(parts[6]),
                        int.Parse(parts[7])));
                    break;
            }
        }
    }
}