using System;

public class Program
{
    public static void Main(string[] args)
    {
        string program = "redacted"; // The input can be find here: https://adventofcode.com/2026/day/2/input
        string waypoints = "roygbv";

        long totalDistance = 0;
        int current = 0;

        foreach (char letter in program)
        {
            int target = waypoints.IndexOf(letter);

            int distance = (target - current + 6) % 6;

            if (distance == 0)
                distance = 6;

            totalDistance += distance;
            current = target;
        }

        Console.WriteLine(totalDistance);
    }
}