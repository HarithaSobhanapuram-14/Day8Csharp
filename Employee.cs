using System;

public class Employee
{
    public int Id { get; set; }
    public string Name { get; set; }

    public Employee() { }

    public Employee(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public void Display()
    {
        Console.WriteLine($"Employee ID: {Id}, Name: {Name}");
    }

    public void Work()
    {
        Console.WriteLine($"{Name} is working...");
    }
}