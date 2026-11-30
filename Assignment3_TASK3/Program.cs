
using System;
using System.Collections.Generic;

// Interface
interface IStudent
{
    void AddStudent(string name, int age);
    void DisplayStudents();
    void SearchStudent(string name);
}

// Student Class
class Student
{
    public string Name { get; set; }
    public int Age { get; set; }

    public Student(string name, int age)
    {
        Name = name;
        Age = age;
    }
}

// Class implementing Interface
class StudentManager : IStudent
{
    // Collection to store student objects
    List<Student> students = new List<Student>();

    // Add Student
    public void AddStudent(string name, int age)
    {
        students.Add(new Student(name, age));
        Console.WriteLine("Student added successfully!");
    }

    // Display Students
    public void DisplayStudents()
    {
        Console.WriteLine("\nStudent List:");

        foreach (Student s in students)
        {
            Console.WriteLine("Name: " + s.Name);
            Console.WriteLine("Age: " + s.Age);
            Console.WriteLine("----------------");
        }
    }

    // Search Student
    public void SearchStudent(string name)
    {
        foreach (Student s in students)
        {
            if (s.Name.Equals(
                name, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Student Found!");
                Console.WriteLine("Name: " + s.Name);
                Console.WriteLine("Age: " + s.Age);
                return;
            }
        }

        Console.WriteLine("Student not found!");
    }
}

// Main Program
class Program
{
    static void Main()
    {
        // Creating StudentManager object
        IStudent manager = new StudentManager();

        // Adding students
        manager.AddStudent("Rahul", 20);
        manager.AddStudent("Priya", 21);
        manager.AddStudent("Amit", 22);

        // Display all students
        manager.DisplayStudents();

        // Search for a student
        Console.WriteLine("\nSearching for Priya:");
        manager.SearchStudent("Priya");

        Console.WriteLine("\nSearching for John:");
        manager.SearchStudent("John");

        Console.ReadLine();
    }
}
