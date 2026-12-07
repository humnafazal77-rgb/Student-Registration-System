using System;
using System.Collections.Generic;

namespace StudentRegistrationSystem
{
    class Program
    {
        static List<Course> courses = new List<Course>();

        static void Main(string[] args)
        {
            string choice = "";

            while (choice != "7")
            {
                Console.WriteLine("========================================");
                Console.WriteLine(" STUDENT REGISTRATION SYSTEM");
                Console.WriteLine("========================================");
                Console.WriteLine();

                Console.WriteLine("2. Add a Course");
                Console.WriteLine("5. Display All Courses");
                Console.WriteLine("7. Exit");

                Console.WriteLine();
                Console.Write("Enter your choice: ");
                choice = Console.ReadLine() ?? "";

                if (choice == "2")
                {
                    AddCourse();
                }
                else if (choice == "5")
                {
                    DisplayAllCourses();
                }
                else if (choice == "7")
                {
                    Console.WriteLine("Thank you for using the Student Registration System!");
                    Console.WriteLine("Goodbye!");
                }
                else
                {
                    Console.WriteLine("Invalid choice. Try again.");
                }

                Console.WriteLine();
            }
        }

        // Find a course
        static Course? FindCourse(string code)
        {
            foreach (Course c in courses)
            {
                if (c.CourseCode == code.Trim().ToUpper())
                {
                    return c;
                }
            }

            return null;
        }

        // Add a new course
        static void AddCourse()
        {
            string code = "";
            string name = "";
            int credits = 0;

            while (code == "")
            {
                Console.Write("Enter Course Code: ");
                code = (Console.ReadLine() ?? "").Trim().ToUpper();

                if (code == "")
                {
                    Console.WriteLine("Course code cannot be empty.");
                }
            }

            // Check duplicate course
            if (FindCourse(code) != null)
            {
                Console.WriteLine("Course already exists.");
                return;
            }

            while (name == "")
            {
                Console.Write("Enter Course Name: ");
                name = (Console.ReadLine() ?? "").Trim();

                if (name == "")
                {
                    Console.WriteLine("Course name cannot be empty.");
                }
            }

            // Check credits
            while (credits < 1 || credits > 6)
            {
                Console.Write("Enter Credits: ");

                try
                {
                    credits = int.Parse(Console.ReadLine() ?? "");

                    if (credits < 1 || credits > 6)
                    {
                        Console.WriteLine("Credits must be between 1 and 6.");
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Enter a valid number.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Number is out of range.");
                }
            }

            Course course = new Course(code, name, credits);
            courses.Add(course);

            Console.WriteLine("Course added successfully!");
        }

        // Display all courses
        static void DisplayAllCourses()
        {
            if (courses.Count == 0)
            {
                Console.WriteLine("No courses have been added yet.");
            }
            else
            {
                foreach (Course c in courses)
                {
                    c.DisplayCourseInfo();
                    Console.WriteLine("----------------------------------------");
                }
            }
        }
    }
} 