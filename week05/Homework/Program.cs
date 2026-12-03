using System;

class Program
{
    static void Main(string[] args)
    {
        // Test base Assignment class
        Assignment simpleAssignment = new Assignment("Tosin Adewale", "Multiplication");
        Console.WriteLine(simpleAssignment.GetSummary());
        Console.WriteLine();

        // Test derived MathAssignment class
        MathAssignment mathAssignment = new MathAssignment("Samuel Adewale", "Fractions", "7.3", "8-19");
        Console.WriteLine(mathAssignment.GetSummary());
        Console.WriteLine(mathAssignment.GetHomeworkList());
        Console.WriteLine();

        // Test derived WritingAssignment class
        WritingAssignment writingAssignment = new WritingAssignment("Mary Waters", "European History", "The Causes of World War II");
        Console.WriteLine(writingAssignment.GetSummary());
        Console.WriteLine(writingAssignment.GetWritingInformation());
    }
}