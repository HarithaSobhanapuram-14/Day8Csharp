using System;
using System.Collections.Generic;

class Student
{
    public string Name;
    public int Marks;
    public int Attendance;
    public int Participation;

    public Student(string name, int marks, int attendance, int participation)
    {
        Name = name;
        Marks = marks;
        Attendance = attendance;
        Participation = participation;
    }
}

class Program
{
    delegate void StudentEvaluation(Student s);

    static void Main()
    {
        List<Student> students = new List<Student>()
        {
            new Student("Haritha", 78, 85, 10),
            new Student("Rahul", 45, 75, 8),
            new Student("Sneha", 92, 95, 9),
            new Student("Kiran", 55, 65, 6)
        };

        StudentEvaluation evaluateStudent = delegate (Student s)
        {
            int totalMarks = s.Marks + s.Attendance + s.Participation;

            Console.WriteLine("Student Name: " + s.Name);
            Console.WriteLine("Marks: " + s.Marks);
            Console.WriteLine("Attendance: " + s.Attendance);
            Console.WriteLine("Participation: " + s.Participation);
            Console.WriteLine("Total Score: " + totalMarks);

            if (totalMarks >= 150)
                Console.WriteLine("Performance: Excellent");
            else if (totalMarks >= 120)
                Console.WriteLine("Performance: Good");
            else
                Console.WriteLine("Performance: Average");

            Console.WriteLine();
        };

        Console.WriteLine("Student Evaluation");
        Console.WriteLine();

        foreach (Student s in students)
        {
            evaluateStudent(s);
        }

        Func<Student, bool> isEligible = s => s.Marks > 50;

        Console.WriteLine("Eligible Students (Marks > 50)");
        foreach (Student s in students)
        {
            if (isEligible(s))
            {
                Console.WriteLine(s.Name);
            }
        }

        Console.WriteLine();

        List<Student> goodPerformers = students.FindAll(s => s.Marks > 50 && s.Attendance > 70);

        Console.WriteLine("Filtered Students Based on Performance");
        foreach (Student s in goodPerformers)
        {
            Console.WriteLine(s.Name + " - Marks: " + s.Marks + ", Attendance: " + s.Attendance);
        }
    }
}
