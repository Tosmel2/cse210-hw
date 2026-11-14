using System;
using System.Collections.Generic;

public class Resume
{
    // Member variables for the person's name and a list of jobs
    public string _name;
    
    // Initialize the list right when declaring it
    public List<Job> _jobs = new List<Job>();

    // Behavior: Displays the name and iterates through the list of jobs
    public void Display()
    {
        Console.WriteLine($"Name: {_name}");
        Console.WriteLine("Jobs:");
        
        // Iterate through each Job instance in the list and call its display method
        foreach (Job job in _jobs)
        {
            job.DisplayJobDetails();
        }
    }
}