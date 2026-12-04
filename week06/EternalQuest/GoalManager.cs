
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;

    private const string DefaultFileName = "eternalquest.txt";

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public void Start()
    {
        bool running = true;

        while (running)
        {
            DisplayPlayerInfo();

            Console.WriteLine("\nMenu:");
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Save Goals");
            Console.WriteLine("4. Load Goals");
            Console.WriteLine("5. Record Goal Event");
            Console.WriteLine("6. View Achievements");
            Console.WriteLine("7. Quit");

            Console.Write("Select a choice: ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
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
                    DisplayAchievements();
                    break;

                case "7":
                    running = false;
                    break;

                default:
                    Console.WriteLine("Please enter a number from 1 to 7.");
                    break;
            }
        }

        Console.WriteLine("\nThanks for playing Eternal Quest. Keep moving forward!");
    }

    public void DisplayPlayerInfo()
    {
        Console.WriteLine("\n==================================");
        Console.WriteLine("           ETERNAL QUEST");
        Console.WriteLine("==================================");

        Console.WriteLine($"Your score: {_score:N0} points");
        Console.WriteLine($"Current level: {GetLevelName()}");
    }

    public void ListGoalNames()
    {
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetShortName()}");
        }
    }

    public void ListGoalDetails()
    {
        Console.WriteLine("\nYour Goals:");

        if (_goals.Count == 0)
        {
            Console.WriteLine("You have not created any goals yet.");
            return;
        }

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine("\nChoose the type of goal:");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");

        Console.Write("Type: ");

        string type = Console.ReadLine() ?? "";

        if (type != "1" && type != "2" && type != "3")
        {
            Console.WriteLine("Invalid goal type.");
            return;
        }

        string name = ReadRequiredText("Goal name: ");
        string description = ReadRequiredText("Goal description: ");

        int points = ReadInt("Points to earn per recording: ", 1);

        if (type == "1")
        {
            SimpleGoal goal = new SimpleGoal(
                name,
                description,
                points
            );

            _goals.Add(goal);
        }
        else if (type == "2")
        {
            EternalGoal goal = new EternalGoal(
                name,
                description,
                points
            );

            _goals.Add(goal);
        }
        else
        {
            int target = ReadInt(
                "How many times must you complete it? ",
                1
            );

            int bonus = ReadInt(
                "Bonus points when the target is reached: ",
                0
            );

            ChecklistGoal goal = new ChecklistGoal(
                name,
                description,
                points,
                target,
                bonus
            );

            _goals.Add(goal);
        }

        Console.WriteLine("Goal created successfully!");
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("Create a goal before recording an event.");
            return;
        }

        Console.WriteLine("\nWhich goal did you accomplish?");

        ListGoalNames();

        int index = ReadInt(
            "Goal number: ",
            1,
            _goals.Count
        ) - 1;

        Goal selectedGoal = _goals[index];

        if (selectedGoal is SimpleGoal && selectedGoal.IsComplete())
        {
            Console.WriteLine(
                "That simple goal has already been completed. No additional points were awarded."
            );

            return;
        }

        if (selectedGoal is ChecklistGoal checklist && checklist.IsComplete())
        {
            Console.WriteLine(
                "That checklist goal is already complete. No additional points were awarded."
            );

            return;
        }

        selectedGoal.RecordEvent();

        int earned = selectedGoal.GetPoints();

        if (selectedGoal is ChecklistGoal completedChecklist
            && completedChecklist.IsComplete())
        {
            earned += completedChecklist.GetBonus();

            Console.WriteLine(
                $"Congratulations! You completed the checklist and earned a {completedChecklist.GetBonus()}-point bonus!"
            );
        }

        int previousScore = _score;

        _score += earned;

        Console.WriteLine($"Well done! You earned {earned} points.");

        CheckMilestone(previousScore);
    }

    public void SaveGoals()
    {
        SaveGoals(DefaultFileName);
    }

    public void SaveGoals(string filename)
    {
        try
        {
            using (StreamWriter outputFile = new StreamWriter(filename))
            {
                outputFile.WriteLine(_score);

                foreach (Goal goal in _goals)
                {
                    outputFile.WriteLine(
                        goal.GetStringRepresentation()
                    );
                }
            }

            Console.WriteLine(
                $"Your score and goals were saved to {Path.GetFullPath(filename)}"
            );
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Could not save your goals: {ex.Message}");
        }
    }

    public void LoadGoals()
    {
        Console.Write(
            $"Enter filename (press Enter for {DefaultFileName}): "
        );

        string filename = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(filename))
        {
            filename = DefaultFileName;
        }

        LoadGoals(filename);
    }

    public void LoadGoals(string filename)
    {
        if (!File.Exists(filename))
        {
            Console.WriteLine("Save file not found.");
            return;
        }

        try
        {
            string[] lines = File.ReadAllLines(filename);

            if (lines.Length == 0)
            {
                Console.WriteLine("The save file is empty.");
                return;
            }

            int loadedScore = int.Parse(lines[0]);

            List<Goal> loadedGoals = new List<Goal>();

            foreach (string line in lines.Skip(1))
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] parts = line.Split('|');

                Goal goal = parts[0] switch
                {
                    "SimpleGoal" =>
                        SimpleGoal.FromString(parts),

                    "EternalGoal" =>
                        EternalGoal.FromString(parts),

                    "ChecklistGoal" =>
                        ChecklistGoal.FromString(parts),

                    _ => throw new FormatException(
                        "Unknown goal type in save file."
                    )
                };

                loadedGoals.Add(goal);
            }

            _score = loadedScore;
            _goals = loadedGoals;

            Console.WriteLine(
                $"Loaded {_goals.Count} goal(s) and {_score:N0} points."
            );
        }
        catch (Exception ex)
        {
            Console.WriteLine(
                $"Could not load the save file: {ex.Message}"
            );
        }
    }

    private string GetLevelName()
    {
        if (_score >= 5000)
        {
            return "Eternal Champion";
        }

        if (_score >= 2500)
        {
            return "Spiritual Champion";
        }

        if (_score >= 1000)
        {
            return "Faithful Disciple";
        }

        return "Quest Beginner";
    }

    private void DisplayAchievements()
    {
        Console.WriteLine("\nAchievements:");

        Console.WriteLine(
            _score >= 100
                ? "[UNLOCKED] First 100 Points"
                : "[LOCKED] First 100 Points"
        );

        Console.WriteLine(
            _score >= 1000
                ? "[UNLOCKED] Faithful Disciple (1,000 points)"
                : "[LOCKED] Faithful Disciple (1,000 points)"
        );

        Console.WriteLine(
            _score >= 2500
                ? "[UNLOCKED] Spiritual Champion (2,500 points)"
                : "[LOCKED] Spiritual Champion (2,500 points)"
        );

        Console.WriteLine(
            _score >= 5000
                ? "[UNLOCKED] Eternal Champion (5,000 points)"
                : "[LOCKED] Eternal Champion (5,000 points)"
        );
    }

    private void CheckMilestone(int previousScore)
    {
        int[] milestones = { 100, 500, 1000, 2500, 5000 };

        foreach (int milestone in milestones)
        {
            if (previousScore < milestone && _score >= milestone)
            {
                Console.WriteLine(
                    $"Achievement unlocked: {milestone:N0} points! Keep up the great work."
                );
            }
        }
    }

    private static string ReadRequiredText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);

            string value = (Console.ReadLine() ?? "").Trim();

            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }

            Console.WriteLine("This field cannot be empty.");
        }
    }

    private static int ReadInt(
        string prompt,
        int minimum,
        int maximum = int.MaxValue)
    {
        while (true)
        {
            Console.Write(prompt);

            if (int.TryParse(Console.ReadLine(), out int value)
                && value >= minimum
                && value <= maximum)
            {
                return value;
            }

            Console.WriteLine(
                $"Enter a whole number between {minimum} and {maximum}."
            );
        }
    }
}