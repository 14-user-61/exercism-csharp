using System;
using System.Collections.Generic;

public class Robot
{
    private static Random random = new Random();
    private static HashSet<string> usedNames = new HashSet<string>();

    private string name;

    public Robot()
    {
        Reset();
    }

    public string Name
    {
        get
        {
            return name;
        }
    }

    public void Reset()
    {
        string newName;
        do
        {
            char letter1 = (char)random.Next('A', 'Z' + 1);
            char letter2 = (char)random.Next('A', 'Z' + 1);
            int numbers = random.Next(0, 1000);

            newName = "" + letter1 + letter2 + numbers.ToString("D3");
        }
        while (usedNames.Contains(newName));

        usedNames.Add(newName);
        name = newName;
    }
} 