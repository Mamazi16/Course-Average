using System;
using System.Collections.Generic;
using System.Globalization;
// MohamadReza Panahandeh
// Course Average

Console.WriteLine("Enter the number of courses :");
int n;
if (!int.TryParse(Console.ReadLine(), out n) || n < 1)
{
    Console.WriteLine("Invalid input! Number must be a positive integer greater than 0");
    return;
}

List<int> grades = new List<int>();
List<int> weights = new List<int>();

for (int i = 0; i < n; i++)
{
    bool valid = false;
    while (!valid)
    {
        Console.WriteLine($"Enter grade and weight for course {i + 1} (e.g., 19 3):");
        string? input = Console.ReadLine()?.Trim();

        if (string.IsNullOrEmpty(input))
        {
            Console.WriteLine("Input is empty!");
            continue;
        }

        string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length != 2)
        {
            Console.WriteLine("Please enter exactly two numbers (grade and weight) separated by a space.");
            continue;
        }

        if (int.TryParse(parts[0], out int grade) && int.TryParse(parts[1], out int weight))
        {
            if (grade < 0 || grade > 20)
            {
                Console.WriteLine("Grade must be in the range of 0 to 20.");
                continue;
            }
            if (weight <= 0)
            {
                Console.WriteLine("Weight must be a positive integer greater than 0.");
                continue;
            }

            grades.Add(grade);
            weights.Add(weight);
            valid = true;
        }
        else
        {
            Console.WriteLine("Invalid characters entered. Please ensure both inputs are valid integers.");
        }
    }
}

double totalWeightedSum = 0;
int totalWeight = 0;

for (int i = 0; i < grades.Count; i++)
{
    totalWeightedSum += (double)grades[i] * weights[i];
    totalWeight += weights[i];
}

if (totalWeight > 0)
{
    double finalAverage = totalWeightedSum / totalWeight;
    Console.WriteLine("--------------------------------------");
    Console.WriteLine($"The final weighted average is: {finalAverage:F2}");
    Console.WriteLine("--------------------------------------");
}
else
{
    Console.WriteLine("Cannot calculate average: Total weight is zero.");
}

