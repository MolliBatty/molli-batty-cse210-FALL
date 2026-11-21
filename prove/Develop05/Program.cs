class Program
{
    static void Main(string[] args)
    {
        Goals goals = new Goals();
        Menu menu = new Menu();

        int choice = 0;
        while (choice != 6)
        {
            goals.DisplayScore();
            choice = menu.DisplayMenu();

            switch (choice)
            {
                case 1:
                    int type = menu.DisplayCreateGoalMenu();
                    if (type == 1)
                    {
                        goals.AddGoal(new SimpleGoal());
                    }
                    else if (type == 2)
                    {
                        goals.AddGoal(new EternalGoal());
                    }
                    else if (type == 3)
                    {
                        goals.AddGoal(new ChecklistGoal());
                    }
                    else
                    {
                        Console.WriteLine("That's not a goal type!");
                    }
                    break;
                case 2:
                    goals.DisplayGoals();
                    break;
                case 3:
                    goals.SaveGoals();
                    break;
                case 4:
                    goals.LoadGoals();
                    break;
                case 5:
                    goals.RecordEvent();
                    break;
                case 6:
                    Console.WriteLine("Goodbye!");
                    break;
                default:
                    Console.WriteLine("That's not a menu option!");
                    break;
            }
        }
    }
}