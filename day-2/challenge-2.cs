using System;
using System.Collections.Generic;

public class Program
{
    public static void Main(string[] args)
    {
        string program = "redacted"; // The input can be find here: https://adventofcode.com/2026/day/2/input

        string colors = "roygbv";

        Dictionary<char, int> counts = new()
        {
            ['r'] = 0,
            ['o'] = 0,
            ['y'] = 0,
            ['g'] = 0,
            ['b'] = 0,
            ['v'] = 0
        };

        foreach (char character in program)
        {
            counts[character]++;
        }

        long totalDistance = 0;
        int current = 0;
        int remaining = program.Length;

        while (remaining > 0)
        {
            int bestDistance = -1;
            char bestColor = '\0';
            int bestTarget = -1;

            foreach (char color in colors)
            {
                if (counts[color] == 0)
                {
                    continue;
                }

                int target = colors.IndexOf(color);
                int distance = (target - current + 6) % 6;

                if (distance == 0)
                {
                    distance = 6;
                }

                if (distance > bestDistance)
                {
                    bestDistance = distance;
                    bestColor = color;
                    bestTarget = target;
                }
            }

            totalDistance += bestDistance;
            counts[bestColor]--;
            current = bestTarget;
            remaining--;
        }

        Console.WriteLine(totalDistance);
    }
}